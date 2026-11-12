using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IReceiptRepository
{
	Task<List<ReceiptEntity>> ReceiptsAsync(CancellationToken ct = default);
	Task<List<ReceiptEntity>> GetReceiptsForDateAsync(DateOnly date, CancellationToken ct = default);
	Task<List<ReceiptEntity>> GetReceiptsForPeriodAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
	Task<List<ReceiptItemEntity>> GetAllItemsAsync(CancellationToken ct);
	Task<List<ReceiptItemEntity>> GetUnmatchedItemsAsync(CancellationToken ct = default);
	Task<List<ReceiptItemEntity>> GetUnmatchedItemsForUpdateAsync(CancellationToken ct = default);
	Task<List<ReceiptItemEntity>> GetItemsForPeriodAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
	Task<List<ReceiptEntity>> GetReceiptsByProductIdAsync(Guid productId, CancellationToken ct = default);
}
