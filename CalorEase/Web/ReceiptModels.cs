namespace CalorEase.Web;

public sealed class ReceiptCard
{
	public Guid Id { get; init; }
	public DateTime PurchaseAt { get; init; }
	public string StoreName { get; init; } = "";
	public bool IsDeleted { get; init; }
	public double TotalKcal { get; init; }
	public double TotalProtein { get; init; }
	public double TotalFat { get; init; }
	public double TotalCarb { get; init; }
	public List<ReceiptLine> Items { get; init; } = [];
	public long TotalSum { get; init; }
}

public sealed class ReceiptLine
{
	public Guid Id { get; init; }
	public string RawName { get; init; } = "";
	public string ProductName { get; init; } = "";
	public double? Quantity { get; init; }
	public string? QuantityUnit { get; init; }
	public long? Price { get; init; }
	public long? Sum { get; init; }
	public double Kcal { get; init; }
	public double Protein { get; init; }
	public double Fat { get; init; }
	public double Carb { get; init; }
	public string Category { get; init; } = "Прочее";
}
