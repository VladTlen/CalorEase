using System;

namespace CalorEase.Desktop.Models;

public class ConsumptionItem
{
	public string ProductName { get; set; } = string.Empty;
	public double Quantity { get; set; }
	public string Unit { get; set; } = "г";
	public double Kcal { get; set; }
	public double Protein { get; set; }
	public double Fat { get; set; }
	public double Carb { get; set; }
	public DateTime ConsumedAt { get; set; }
}
