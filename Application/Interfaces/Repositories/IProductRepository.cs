using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IProductRepository
{
	Task<List<ProductEntity>> GetActiveProductsAsync(CancellationToken cancellationToken = default);
	Task<List<ProductEntity>> GetProductsAsync(CancellationToken cancellationToken = default);
	Task<ProductEntity?> GetByIdAsync(Guid id, CancellationToken ct = default);
	Task UpdateAsync(ProductEntity entity, CancellationToken ct = default);

}
