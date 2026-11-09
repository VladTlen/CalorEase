using Domain.Entities;
using Receipts.Tests.Models;
using System.Globalization;

namespace Receipts.Tests.Helpers;

public static class ReceiptEntityExtensions
{
	public static TestReceipt ToTestReceipt(this ReceiptEntity entity)
	{
		return new TestReceipt
		{
			PurchaseDateTime = entity.PurchaseAt,
			Items = entity.Items.Select(i => new TestReceiptItem
			{
				RawName = i.RawName,
				Price = i.Price.HasValue
					? (i.Price.Value / 100.0).ToString("0.00", CultureInfo.InvariantCulture)
					: "",
				Quantity = i.Quantity.HasValue && !string.IsNullOrEmpty(i.QuantityUnit)
					? $"{i.Quantity.Value.ToString(CultureInfo.InvariantCulture)} {i.QuantityUnit}"
					: i.Quantity?.ToString(CultureInfo.InvariantCulture) ?? "",
				TotalPrice = i.Sum.HasValue
					? (i.Sum.Value / 100.0).ToString("0.00", CultureInfo.InvariantCulture)
					: ""
			}).ToList()
		};
	}
}
