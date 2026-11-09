using Domain.Enums;

namespace Shared;

public class ProductDto
{
	public Guid Id { get; set; }
	public string DisplayName { get; set; } = string.Empty;
	public List<string> NameAliases { get; set; } = new();
	public double? Kcal { get; set; }
	public double? Protein { get; set; }
	public double? Fat { get; set; }
	public double? Carb { get; set; }
	public UnitSizeType? DefaultUnit { get; set; }
	public double? UnitSize { get; set; }
	public int? ShelfLifeDays { get; set; }
}
