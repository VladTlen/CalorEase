namespace Shared;

public class PurchaseItemDto
{
	public Guid ProductId { get; set; }
	public string ProductName { get; set; } = "";
	public double Quantity { get; set; }
	public string QuantityUnit { get; set; } = "";
	public double AmountInBase { get; set; }
	public double? Kcal { get; set; }
	public double? Protein { get; set; }
	public double? Fat { get; set; }
	public double? Carb { get; set; }
}
