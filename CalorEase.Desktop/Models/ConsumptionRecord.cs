using System;

namespace CalorEase.Desktop.Models;

public class ConsumptionRecord
{
	public int Id { get; set; }
	public Guid ProductId { get; set; }
	public double Quantity { get; set; }
	public DateTime ConsumedAt { get; set; }
}