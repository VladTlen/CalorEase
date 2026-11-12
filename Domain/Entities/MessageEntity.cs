namespace Domain.Entities;

public class MessageEntity
{
	public Guid Id { get; init; } = Guid.NewGuid();
	public Guid EmailAccountId { get; set; }
	public string MessageId { get; set; } = null!;
	public string? Subject { get; set; }
	public string? Sender { get; set; }
	public string? HtmlBody { get; set; }
	public DateTime ReceivedAt { get; set; }
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public List<ReceiptEntity> Receipts { get; set; } = new();
}
