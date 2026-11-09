using CalorEase.Desktop.Extensions;
using System;

namespace CalorEase.Desktop.Models;

public class ProductStorageItem
{
	public Guid ProductId { get; set; }
	public string DisplayName { get; set; } = string.Empty;
	public double TotalQuantity { get; set; }  // общее количество из чеков
	public double UsedQuantity { get; set; }
	public string Unit { get; set; } = "г";
	public double? Kcal { get; set; }
	public double? Protein { get; set; }
	public double? Fat { get; set; }
	public double? Carb { get; set; }
	public DateTime? NearestExpiration { get; set; } // ближайший срок годности
	public bool IsExpired => NearestExpiration.HasValue && NearestExpiration.Value < DateTime.Today;
	public double AvailableQuantity => Math.Max(0, TotalQuantity - UsedQuantity);

	public string FormattedQuantity => TotalQuantity.ToDisplayString(Unit);

	public string FormattedUsed => UsedQuantity.ToDisplayString(Unit);

	public string FormattedAvailable => AvailableQuantity.ToDisplayString(Unit);

	public string ExpiryInfo =>
		NearestExpiration switch
		{
			null => "—",
			var d when d.Value.Date < DateTime.Today =>
				$"Просрочен на {(DateTime.Today - d.Value.Date).Days} дн.",
			var d when d.Value.Date == DateTime.Today =>
				"Истекает сегодня",
			var d when d.Value.Date == DateTime.Today.AddDays(1) =>
				"Истекает завтра",
			var d =>
				$"Осталось {(d.Value.Date - DateTime.Today).Days} дн."
		};
}
