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
	private readonly ApiClient _api;

	[ObservableProperty]
	private DateTimeOffset? _startDate = DateTimeOffset.Now.AddDays(-7);

	[ObservableProperty]
	private DateTimeOffset? _endDate = DateTimeOffset.Now;

	[ObservableProperty]
	private string _reportText = string.Empty;

	public ReportViewModel(ApiClient api)
	{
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
