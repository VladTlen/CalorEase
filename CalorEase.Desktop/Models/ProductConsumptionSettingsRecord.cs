using System;

namespace CalorEase.Desktop.Models;

public class ProductConsumptionSettingsRecord
{
	// Используем ProductId как PK / FK к справочнику продуктов
	public Guid ProductId { get; set; }
	public int Mode { get; set; }
	public double Quantity { get; set; }
	public string Unit { get; set; } = "г";
	public bool ActiveForAllDays { get; set; }
	public string? DaysOfWeekCsv { get; set; } // хранит номера дней через запятую, например "1,2,3"
	public bool ApplyOnPurchase { get; set; }
}
