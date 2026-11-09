using Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CalorEase;

public sealed class EmailFetchWorker(
	IServiceScopeFactory scopeFactory,
	ILogger<EmailFetchWorker> logger,
	IConfiguration configuration,
	SyncState syncState) : BackgroundService
{
	private const int DefaultIntervalMinutes = 15;

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		var configuredMinutes = configuration.GetValue<int?>("Email:FetchIntervalMinutes");
		var intervalMinutes = configuredMinutes is > 0 ? configuredMinutes.Value : DefaultIntervalMinutes;

		await RunTickAsync(stoppingToken);
		if (stoppingToken.IsCancellationRequested)
			return;

		using var timer = new PeriodicTimer(TimeSpan.FromMinutes(intervalMinutes));

		try
		{
			while (await timer.WaitForNextTickAsync(stoppingToken))
			{
				await RunTickAsync(stoppingToken);
			}
		}
		catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
		{
			// Штатная остановка worker.
		}
	}

	private async Task RunTickAsync(CancellationToken ct)
	{
		logger.LogInformation("EmailFetchWorker: fetch started");

		try
		{
			using var scope = scopeFactory.CreateScope();
			var processingService = scope.ServiceProvider.GetRequiredService<IProcessingService>();
			await processingService.ProcessAsync(ct);

			syncState.RecordSuccess();
			logger.LogInformation("EmailFetchWorker: fetch success");
		}
		catch (OperationCanceledException) when (ct.IsCancellationRequested)
		{
			// Штатная остановка worker.
		}
		catch (Exception ex)
		{
			syncState.RecordFailure(ex.Message);
			logger.LogError(ex, "EmailFetchWorker: fetch failed");
		}
	}
}
