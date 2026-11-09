namespace Shared;

public class ReceiptItemDto
{
	public Guid ProductId { get; set; }
	public string RawName { get; set; } = string.Empty;
	public double? Quantity { get; set; }
	public string? QuantityUnit { get; set; }
	public DateTime? PurchaseDate { get; set; }
}
