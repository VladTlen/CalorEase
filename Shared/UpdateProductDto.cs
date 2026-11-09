using Domain.Enums;

namespace Shared;

public class UpdateProductDto
{
	public double? Kcal { get; set; }
	public double? Protein { get; set; }
	public double? Fat { get; set; }
	public double? Carb { get; set; }
	public int? ShelfLifeDays { get; set; }
	public UnitSizeType? DefaultUnit { get; set; }
	public double? UnitSize { get; set; }
}
