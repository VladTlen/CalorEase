namespace Domain.Entities;

public class ProductNutrientEntity
{
	public Guid Id { get; set; }
	public Guid ProductId { get; set; }
	public ProductEntity Product { get; set; } = null!;
	public Guid NutrientId { get; set; }
	public NutrientEntity Nutrient { get; set; } = null!;
	public double AmountPerBase { get; set; }   // количество на 100г / 100мл
	public string BaseUnit { get; set; } = "100g"; // базовая единица (100g, 100ml, порция)
}
