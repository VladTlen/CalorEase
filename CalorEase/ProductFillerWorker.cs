using Application.Interfaces.Services;

namespace CalorEase;

public sealed class ProductFillerWorker(
	IServiceScopeFactory scopeFactory,
	ILogger<ProductFillerWorker> logger,
	IConfiguration configuration) : BackgroundService
{
	private const int DefaultIntervalMinutes = 10;
	private const int DefaultBatchSize = 10;

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		var configuredMinutes = configuration.GetValue<int?>("Products:FillerIntervalMinutes");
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
		if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("OPENROUTER_API_KEY"))
			|| string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("TAVILY_API_KEY")))
		{
			logger.LogWarning(
				"ProductFillerWorker: OPENROUTER_API_KEY или TAVILY_API_KEY не заданы, Filler пропущен.");
			return;
		}

		var configuredBatchSize = configuration.GetValue<int?>("Products:FillerBatchSize");
		var batchSize = configuredBatchSize is > 0 ? configuredBatchSize.Value : DefaultBatchSize;

		logger.LogInformation("ProductFillerWorker: started");

		try
		{
			await using var scope = scopeFactory.CreateAsyncScope();
			var filler = scope.ServiceProvider.GetRequiredService<IProductFiller>();
			var processed = await filler.FillAsync(batchSize, ct);
			logger.LogInformation("ProductFillerWorker: completed, обработано {Processed}.", processed);
		}
		catch (OperationCanceledException) when (ct.IsCancellationRequested)
		{
			// Штатная остановка worker.
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "ProductFillerWorker: failed");
		}
	}
}
