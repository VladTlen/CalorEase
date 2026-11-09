using CalorEase.Desktop.Enums;
using System;
using System.Collections.Generic;

namespace CalorEase.Desktop.Models;

public class ProductConsumptionSettings
{
	public Guid ProductId { get; set; }
	public ConsumptionModeType Mode { get; set; } = ConsumptionModeType.Standard;

	// Общие параметры (расширяемые)
	public double Quantity { get; set; } = 100;
	public string Unit { get; set; } = "г";

	// Параметры для AutomaticDaily
	public bool ActiveForAllDays { get; set; } = true;
	public List<DayOfWeek>? DaysOfWeek { get; set; }

	// Флаг для InstantOnPurchase (при желании можно расширить)
	public bool ApplyOnPurchase { get; set; } = true;
}
