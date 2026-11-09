using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;

namespace Receipts.Parsers;

public class LifeMartParser : IReceiptParser
{
	public string Version => "1.0";
	public string Sender => "info@lifemart.ru";

	public ReceiptEntity Parse(string rawHtml, CancellationToken ct = default)
	{
		if (string.IsNullOrWhiteSpace(rawHtml))
			return new ReceiptEntity
			{
				PurchaseAt = null,
				Status = ProcessingStatus.Failed,
				ErrorMessage = "Пустой HTML"
			};

		var errors = new List<string>();

		try
		{
			// 1) Декодируем HTML сущности и приводим к единой строке
			string decoded = WebUtility.HtmlDecode(rawHtml);

			// 2) Парсинг даты
			DateTime? purchase = null;
			var dateMatch = Regex.Match(decoded, @"Приход\s+(\d{2}\.\d{2}\.\d{4}\s+\d{2}:\d{2})", RegexOptions.IgnoreCase);
			if (dateMatch.Success)
			{
				var dateStr = dateMatch.Groups[1].Value.Trim();
				if (DateTime.TryParseExact(dateStr, "dd.MM.yyyy HH:mm", CultureInfo.GetCultureInfo("ru-RU"),
										   DateTimeStyles.AssumeLocal, out var parsedDt))
				{
					purchase = parsedDt.ToUniversalTime();
				}
				else
				{
					errors.Add($"Не удалось распарсить дату: '{dateStr}'");
				}
			}
			else
			{
				errors.Add("Дата не найдена в HTML");
			}

			var receipt = new ReceiptEntity
			{
				PurchaseAt = purchase,
				Status = ProcessingStatus.Parsed
			};

			// 3) Парсинг товаров
			var items = new List<ReceiptItemEntity>();
			var itemPattern = new Regex(
				@"<span[^>]*>\s*\d+\.?\s*([^<]+?)</span>.*?" +                    // 1: название (после номера и точки)
				@"<span[^>]*>\s*([\d\.,]+)\s*</span>[^<]*</td>\s*" +              // 2: цена (в следующем <td>)
				@"<td[^>]*>.*?<span[^>]*>\s*([\d\.,]+)\s*</span>.*?</td>\s*" +    // 3: количество
				@"<td[^>]*>.*?<span[^>]*>\s*([\d\.,]+)\s*</span>",                // 4: сумма
				RegexOptions.Singleline | RegexOptions.IgnoreCase);

			foreach (Match m in itemPattern.Matches(decoded))
			{
				try
				{
					var rawName = m.Groups[1].Value.Trim();
					var priceStr = m.Groups[2].Value.Trim().Replace(',', '.');
					var qtyStr = m.Groups[3].Value.Trim().Replace(',', '.');
					var totalStr = m.Groups[4].Value.Trim().Replace(',', '.');

					if (!TryParseMoney(priceStr, out var priceValue))
					{
						errors.Add($"Некорректная цена '{priceStr}' для товара '{rawName}'");
						continue;
					}
					if (!double.TryParse(qtyStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var qtyValue))
					{
						errors.Add($"Некорректное количество '{qtyStr}' для товара '{rawName}'");
						continue;
					}
					if (!TryParseMoney(totalStr, out var totalValue))
					{
						errors.Add($"Некорректная сумма '{totalStr}' для товара '{rawName}'");
						continue;
					}

					receipt.Items.Add(new ReceiptItemEntity
					{
						ReceiptEntityId = receipt.Id,
						RawName = rawName,
						Price = priceValue,
						Quantity = qtyValue,
						Sum = totalValue
					});
				}
				catch (Exception ex)
				{
					errors.Add($"Ошибка парсинга товара: {ex.Message}");
				}
			}

			if (errors.Any())
			{
				receipt.Status = ProcessingStatus.Failed;
				receipt.ErrorMessage = string.Join("; ", errors);
			}

			return receipt;
		}
		catch (Exception ex)
		{
			return new ReceiptEntity
			{
				Status = ProcessingStatus.Failed,
				ErrorMessage = $"Критическая ошибка: {ex.Message}"
			};
		}
	}

	private bool TryParseMoney(string value, out long result)
	{
		result = 0;
		if (string.IsNullOrWhiteSpace(value))
			return false;

		value = value.Replace(',', '.');
		if (!decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var d))
			return false;

		result = (long)Math.Round(d * 100);
		return true;
	}
}
