using Application.Interfaces.Repositories;
using Application.Interfaces.Services;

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
			await using var scope = scopeFactory.CreateAsyncScope();
			var emailAccountRepository = scope.ServiceProvider.GetRequiredService<IEmailAccountRepository>();
			var account = await emailAccountRepository.GetActiveAsync(ct);
			if (account is null)
			{
				logger.LogWarning("EmailFetchWorker: нет активного email-ящика, тик пропущен.");
				return;
			}

			var processingService = scope.ServiceProvider.GetRequiredService<IProcessingService>();
			await processingService.ProcessAsync(account, ct);

			syncState.RecordSuccess();
			logger.LogInformation("EmailFetchWorker: fetch success");
		}
		catch (OperationCanceledException) when (ct.IsCancellationRequested)
		{
			// Штатная остановка worker.
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "EmailFetchWorker: fetch failed");
			syncState.RecordFailure(ex.Message);
		}
	}
}
