namespace Shared;

public class ProductQuantityDto
{
	public Guid ProductId { get; set; }
	public string DisplayName { get; set; } = string.Empty;
	public double TotalQuantity { get; set; }
	public string DefaultUnit { get; set; } = "г";
}
