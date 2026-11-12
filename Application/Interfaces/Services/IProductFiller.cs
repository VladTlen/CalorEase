namespace Application.Interfaces.Services;

public interface IProductFiller
{
	Task<int> FillAsync(int maxCandidates, CancellationToken ct = default);
}
