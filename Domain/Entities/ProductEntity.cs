using Domain.Enums;

namespace Domain.Entities;

public class ProductEntity
{
	public Guid Id { get; set; }
	public string DisplayName { get; set; } = "";
	public string? Category { get; set; }
	public bool IsIgnored { get; set; }
	public double? Kcal { get; set; }
	public double? Protein { get; set; }
	public double? Fat { get; set; }
	public double? Carb { get; set; }
	public int? ShelfLifeDays { get; set; }
	public UnitSizeType DefaultUnit { get; set; } = UnitSizeType.None;
	public double? UnitSize { get; set; }
	public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
	public bool IsActive { get; set; } = true;
	public List<string> NameAliases { get; set; } = new();
	public List<ProductNutrientEntity> ProductNutrients { get; set; } = new();
}
