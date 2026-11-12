namespace Application.Interfaces.Services;

public interface IProductCandidateCollector
{
	Task<int> CollectAsync(CancellationToken ct = default);
}
