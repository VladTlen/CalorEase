namespace Shared;

public class ConsumptionDto
{
	public Guid ProductId { get; set; }
	public double Quantity { get; set; }
	public DateTime ConsumedAt { get; set; }
}
