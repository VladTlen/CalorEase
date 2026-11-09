using Domain.Enums;

namespace Domain.Entities;

public class ReceiptItemEntity
{
	public Guid Id { get; init; } = Guid.NewGuid();
	public Guid ReceiptEntityId { get; set; }
	public ReceiptEntity Receipt { get; set; } = null!;
	public Guid? ProductId { get; set; }
	public ProductEntity? Product { get; set; }
	public string RawName { get; set; } = "";
	public long? Price { get; set; }
	public double? Quantity { get; set; }
	public string? QuantityUnit { get; set; }
	public long? Sum { get; set; }
	public ProcessingStatus Status { get; set; } = ProcessingStatus.Received;
	public DateTime? ExpirationDate { get; set; }
}
