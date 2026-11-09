using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace CalorEase.WebApi.Controllers;

[ApiController]
[Route("api/sync")]
public class SyncController : ControllerBase
{
	private const int DefaultStaleThresholdMinutes = 60;
	private readonly SyncState _syncState;
	private readonly int _staleThresholdMinutes;

	public SyncController(SyncState syncState, IConfiguration configuration)
	{
		_syncState = syncState;

		var configuredMinutes = configuration.GetValue<int?>("Email:StaleThresholdMinutes");
		_staleThresholdMinutes = configuredMinutes is > 0
			? configuredMinutes.Value
			: DefaultStaleThresholdMinutes;
	}

	[HttpGet("status")]
	public IActionResult GetStatus()
	{
		var lastFetchAt = _syncState.LastFetchAt;
		var isStale = lastFetchAt is null
			|| DateTime.UtcNow - lastFetchAt.Value > TimeSpan.FromMinutes(_staleThresholdMinutes);

		return Ok(new
		{
			lastFetchAt,
			lastErrorAt = _syncState.LastErrorAt,
			lastErrorMessage = _syncState.LastErrorMessage,
			totalFetches = _syncState.TotalFetches,
			failedFetches = _syncState.FailedFetches,
			isStale
		});
	}
}
