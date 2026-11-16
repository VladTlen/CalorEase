namespace Application.DTOs;

public sealed class NutritionContributionDto
{
	public Guid ProductId { get; set; }
	public string ProductName { get; set; } = "";
	public double Amount { get; set; }
}
