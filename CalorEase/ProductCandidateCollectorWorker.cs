using Application.Interfaces.Services;

namespace CalorEase;

public sealed class ProductCandidateCollectorWorker(
	IServiceScopeFactory scopeFactory,
	ILogger<ProductCandidateCollectorWorker> logger,
	IConfiguration configuration) : BackgroundService
{
	private const int DefaultIntervalMinutes = 10;

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		var configuredMinutes = configuration.GetValue<int?>("Products:CandidateCollectIntervalMinutes");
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
		logger.LogInformation("ProductCandidateCollector: started");

		try
		{
			await using var scope = scopeFactory.CreateAsyncScope();
			var collector = scope.ServiceProvider.GetRequiredService<IProductCandidateCollector>();
			var count = await collector.CollectAsync(ct);
			logger.LogInformation("ProductCandidateCollector: completed, {Count} названий.", count);
		}
		catch (OperationCanceledException) when (ct.IsCancellationRequested)
		{
			// Штатная остановка worker.
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "ProductCandidateCollector: failed");
		}
	}
}
