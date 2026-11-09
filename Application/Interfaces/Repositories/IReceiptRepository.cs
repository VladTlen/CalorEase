using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IReceiptRepository
{
	Task<List<ReceiptEntity>> ReceiptsAsync();
	Task<List<ReceiptItemEntity>> GetAllItemsAsync(CancellationToken ct);
	Task<List<ReceiptEntity>> GetReceiptsByProductIdAsync(Guid productId, CancellationToken ct = default);
}
