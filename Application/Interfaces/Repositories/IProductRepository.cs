using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IProductRepository
{
	Task<List<ProductEntity>> GetActiveProductsAsync(CancellationToken cancellationToken = default);
	Task<List<ProductEntity>> GetProductsAsync(CancellationToken cancellationToken = default);
	Task<ProductEntity?> GetByIdAsync(Guid id, CancellationToken ct = default);
	Task AddAsync(ProductEntity entity, CancellationToken ct = default) =>
		throw new NotSupportedException("Репозиторий продуктов не поддерживает добавление.");
	Task UpdateAsync(ProductEntity entity, CancellationToken ct = default);

}
