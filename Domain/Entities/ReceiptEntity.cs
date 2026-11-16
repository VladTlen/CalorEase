using Domain.Enums;

namespace Domain.Entities;

public class ReceiptEntity
{
	public Guid Id { get; init; } = Guid.NewGuid();
	public Guid EmailAccountId { get; set; }
	public Guid? MessageEntityId { get; set; }
	public MessageEntity? Message { get; set; }
	public DateTime? PurchaseAt { get; set; }
	public string? StoreName { get; set; }
	public bool IsDeleted { get; set; }
	public DateTime? DeletedAt { get; set; }
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public ProcessingStatus Status { get; set; } = ProcessingStatus.Received;
	public string? ErrorMessage { get; set; }
	public List<ReceiptItemEntity> Items { get; set; } = new();
}
