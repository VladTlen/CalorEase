namespace Shared;

public class PurchasesReportDto
{
	public DateTime Date { get; set; }
	public List<PurchaseItemDto> Items { get; set; } = new();
}
