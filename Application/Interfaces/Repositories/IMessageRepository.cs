using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IMessageRepository
{
	Task SaveMessagesAsync(IEnumerable<MessageEntity> messages, CancellationToken ct = default);
	Task<DateTime?> LastMessageDateAsync(CancellationToken ct = default);
	Task<HashSet<string>> FilterNewIdsAsync(IEnumerable<string> messageIds, CancellationToken ct = default);
	Task<List<ReceiptEntity>> GetReceiptsForRematchAsync(CancellationToken ct = default);
	Task UpdateReceiptsAsync(IEnumerable<ReceiptEntity> receipts, CancellationToken ct = default);
}

