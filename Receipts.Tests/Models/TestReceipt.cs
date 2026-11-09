namespace Receipts.Tests.Models;

public class TestReceipt
{
	public DateTime? PurchaseDateTime { get; set; }
	public List<TestReceiptItem> Items { get; set; } = new();
}
