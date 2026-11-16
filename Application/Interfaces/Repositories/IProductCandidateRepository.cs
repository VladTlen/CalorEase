using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IProductCandidateRepository
{
	Task<List<ProductCandidateEntity>> GetAllAsync(CancellationToken ct = default);
	Task<List<ProductCandidateEntity>> GetFilledAsync(int limit, CancellationToken ct = default);
	Task AddRangeAsync(IEnumerable<ProductCandidateEntity> candidates, CancellationToken ct = default);
	Task SaveChangesAsync(CancellationToken ct = default);
}
