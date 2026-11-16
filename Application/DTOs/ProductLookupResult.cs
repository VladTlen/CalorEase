using Domain.Enums;

namespace Application.DTOs;

public sealed class ProductLookupResult
{
	public string DisplayName { get; set; } = "";
	public List<string> Aliases { get; set; } = new();
	public double Kcal { get; set; }
	public double Protein { get; set; }
	public double Fat { get; set; }
	public double Carb { get; set; }
	public UnitSizeType DefaultUnit { get; set; }
	public double? UnitSize { get; set; }
	public int? ShelfLifeDays { get; set; }
	public string SourceUrl { get; set; } = "";
	public double Confidence { get; set; }
	public string Model { get; set; } = "";
}
