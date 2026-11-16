namespace Application.Services;

public sealed class ProductLookupUsage
{
	private long _tavilyRequests;
	private long _openRouterRequests;

	public long TavilyRequests => Interlocked.Read(ref _tavilyRequests);
	public long OpenRouterRequests => Interlocked.Read(ref _openRouterRequests);

	public void RecordTavilyRequest() => Interlocked.Increment(ref _tavilyRequests);
	public void RecordOpenRouterRequest() => Interlocked.Increment(ref _openRouterRequests);
}
