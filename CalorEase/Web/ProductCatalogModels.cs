using Domain.Enums;

namespace CalorEase.Web;

public sealed class ProductListItem
{
	public Guid Id { get; init; }
	public string Name { get; init; } = "";
	public string Category { get; init; } = "Прочее";
	public bool IsAutoCategory { get; init; }
	public double? Kcal { get; init; }
	public double? Protein { get; init; }
	public double? Fat { get; init; }
	public double? Carb { get; init; }
	public UnitSizeType DefaultUnit { get; init; }
	public double? UnitSize { get; init; }
	public int PurchaseCount { get; init; }
	public DateTime? LastPurchaseAt { get; init; }
}

public sealed class ProductInfo
{
	public Guid Id { get; init; }
	public string Name { get; init; } = "";
	public string Category { get; init; } = "Прочее";
	public bool IsAutoCategory { get; init; }
	public bool IsIgnored { get; init; }
	public double? Kcal { get; init; }
	public double? Protein { get; init; }
	public double? Fat { get; init; }
	public double? Carb { get; init; }
	public UnitSizeType DefaultUnit { get; init; }
	public double? UnitSize { get; init; }
	public int? ShelfLifeDays { get; init; }
	public int PurchaseCount { get; init; }
	public DateTime? LastPurchaseAt { get; init; }
	public IReadOnlyList<string> NameAliases { get; init; } = [];
}
