using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input.Platform;
using CalorEase.Desktop.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalorEase.Desktop.ViewModels;

public partial class ReportViewModel : ObservableObject
{
	private readonly LocalStorageService _storage;
	private readonly ApiClient _api;

	[ObservableProperty]
	private DateTimeOffset? _startDate = DateTimeOffset.Now.AddDays(-7);

	[ObservableProperty]
	private DateTimeOffset? _endDate = DateTimeOffset.Now;

	[ObservableProperty]
	private string _reportText = string.Empty;

	public ReportViewModel(LocalStorageService storage, ApiClient api)
	{
		_storage = storage;
		_api = api;
	}

	[RelayCommand]
	private async Task GenerateReport()
	{
		if (!StartDate.HasValue || !EndDate.HasValue)
		{
			ReportText = "Выберите даты.";
			return;
		}

		var from = StartDate.Value.Date;
		var to = EndDate.Value.Date;

		// Предполагаем, что в ApiClient добавлен метод GetPurchasesReportAsync(from,to)
		var report = await _api.GetPurchasesReportAsync(from, to);

		var sb = new StringBuilder();
		sb.AppendLine($"Отчёт о покупках с {from:dd.MM.yyyy} по {to:dd.MM.yyyy}");
		sb.AppendLine();

		foreach (var day in report.OrderByDescending(r => r.Date))
		{
			sb.AppendLine(day.Date.ToString("yyyy-MM-dd"));
			sb.AppendLine("-------------------------------------------------------------");
			sb.AppendLine("Продукт                   | Кол-во | Ед. | Грамм | Ккал  | Б  | Ж   | У");
			foreach (var item in day.Items)
			{
				// форматирование под пример (фиксированные колонки, можно улучшить)
				sb.AppendLine($"{item.ProductName.PadRight(25).Substring(0, Math.Min(25, item.ProductName.Length))} | {item.Quantity,5} | {item.QuantityUnit,3} | {item.AmountInBase,5} | {item.Kcal ?? 0,5} | {item.Protein ?? 0,4} | {item.Fat ?? 0,4} | {item.Carb ?? 0,4}");
			}
			sb.AppendLine();
		}

		ReportText = sb.ToString();
	}
	//[RelayCommand]
	//private async Task GenerateReport()
	//{
	//	if (!StartDate.HasValue || !EndDate.HasValue)
	//	{
	//		ReportText = "Выберите даты.";
	//		return;
	//	}

	//	var from = StartDate.Value.Date;
	//	var to = EndDate.Value.Date.AddDays(1).AddTicks(-1); // конец дня

	//	var records = await _storage.GetConsumptionsForPeriodAsync(from, to);
	//	var products = await _api.GetProductsAsync();
	//	var dict = products.ToDictionary(p => p.Id);

	//	var sb = new StringBuilder();
	//	sb.AppendLine($"Отчёт о питании с {StartDate:dd.MM.yyyy} по {EndDate:dd.MM.yyyy}");
	//	sb.AppendLine();

	//	var grouped = records.GroupBy(r => r.ConsumedAt.Date);

	//	foreach (var dayGroup in grouped.OrderBy(g => g.Key))
	//	{
	//		double dayKcal = 0, dayProtein = 0, dayFat = 0, dayCarb = 0;
	//		sb.AppendLine($"--- {dayGroup.Key:dd.MM.yyyy} ---");
	//		foreach (var rec in dayGroup)
	//		{
	//			if (!dict.TryGetValue(rec.ProductId, out var prod))
	//				continue;
	//			double factor = rec.Quantity / 100.0;
	//			dayKcal += (prod.Kcal ?? 0) * factor;
	//			dayProtein += (prod.Protein ?? 0) * factor;
	//			dayFat += (prod.Fat ?? 0) * factor;
	//			dayCarb += (prod.Carb ?? 0) * factor;
	//			sb.AppendLine($"  {prod.DisplayName}: {rec.Quantity:F1} г = {((prod.Kcal ?? 0) * factor):F0} ккал");
	//		}
	//		sb.AppendLine($"  Итого за день: {dayKcal:F0} ккал, белки {dayProtein:F1} г, жиры {dayFat:F1} г, углеводы {dayCarb:F1} г");
	//		sb.AppendLine();
	//	}

	//	double totalKcal = 0, totalProtein = 0, totalFat = 0, totalCarb = 0;
	//	foreach (var rec in records)
	//	{
	//		if (!dict.TryGetValue(rec.ProductId, out var prod))
	//			continue;
	//		double factor = rec.Quantity / 100.0;
	//		totalKcal += (prod.Kcal ?? 0) * factor;
	//		totalProtein += (prod.Protein ?? 0) * factor;
	//		totalFat += (prod.Fat ?? 0) * factor;
	//		totalCarb += (prod.Carb ?? 0) * factor;
	//	}

	//	sb.AppendLine($"Общие итоги за период:");
	//	sb.AppendLine($"  Ккал: {totalKcal:F0}");
	//	sb.AppendLine($"  Белки: {totalProtein:F1} г");
	//	sb.AppendLine($"  Жиры: {totalFat:F1} г");
	//	sb.AppendLine($"  Углеводы: {totalCarb:F1} г");
	//	sb.AppendLine();
	//	sb.AppendLine("Рекомендация: ... (здесь можно добавить анализ)");

	//	ReportText = sb.ToString();
	//}

	[RelayCommand]
	private async Task CopyReportAsync()
	{
		if (string.IsNullOrEmpty(ReportText))
			return;

		if (Avalonia.Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
		{
			var topLevel = TopLevel.GetTopLevel(desktop.MainWindow);
			if (topLevel?.Clipboard != null)
			{
				await topLevel.Clipboard.SetTextAsync(ReportText);
			}
		}
	}
}
