namespace Application.DTOs;

public class MonthlyNutritionDto
{
	public DateOnly From { get; set; }
	public DateOnly To { get; set; }
	public int Days { get; set; }
	public string SourceLabel { get; set; } = "";
	public double Kcal { get; set; }
	public double Protein { get; set; }
	public double Fat { get; set; }
	public double Carb { get; set; }
	public int ItemsCount { get; set; }
}
