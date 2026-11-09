namespace CalorEase;

public sealed class SyncState
{
	private readonly object _lock = new();
	private DateTime? _lastFetchAt;
	private DateTime? _lastErrorAt;
	private string? _lastErrorMessage;
	private int _totalFetches;
	private int _failedFetches;

	public DateTime? LastFetchAt
	{
		get
		{
			lock (_lock)
			{
				return _lastFetchAt;
			}
		}
	}

	public DateTime? LastErrorAt
	{
		get
		{
			lock (_lock)
			{
				return _lastErrorAt;
			}
		}
	}

	public string? LastErrorMessage
	{
		get
		{
			lock (_lock)
			{
				return _lastErrorMessage;
			}
		}
	}

	public int TotalFetches
	{
		get
		{
			lock (_lock)
			{
				return _totalFetches;
			}
		}
	}

	public int FailedFetches
	{
		get
		{
			lock (_lock)
			{
				return _failedFetches;
			}
		}
	}

	public void RecordSuccess()
	{
		lock (_lock)
		{
			_lastFetchAt = DateTime.UtcNow;
			_totalFetches++;
		}
	}

	public void RecordFailure(string message)
	{
		lock (_lock)
		{
			_lastErrorAt = DateTime.UtcNow;
			_lastErrorMessage = message;
			_totalFetches++;
			_failedFetches++;
		}
	}
}
