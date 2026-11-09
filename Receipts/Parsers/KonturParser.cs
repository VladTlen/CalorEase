using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;

namespace Receipts.Parsers;

public class KonturParser : IReceiptParser
{
	public string Version => "1.0";
	public string Sender => "robot@checkkontur.ru";

	public ReceiptEntity Parse(string rawHtml, CancellationToken token = default)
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
			string decoded = WebUtility.HtmlDecode(rawHtml).Replace("\u00A0", " ");

			// 2) Парсинг даты
			DateTime? purchase = null;
			var dateRegex = new Regex(@"\b(\d{2}\.\d{2}\.\d{4})\s*(?:в)?\s*(\d{2}:\d{2})", RegexOptions.IgnoreCase);
			var dateMatch = dateRegex.Match(decoded);
			if (dateMatch.Success)
			{
				var ds = dateMatch.Groups[1].Value.Trim();
				var ts = dateMatch.Groups[2].Value.Trim();
				var combined = $"{ds} {ts}";
				if (DateTime.TryParseExact(combined, "dd.MM.yyyy HH:mm", CultureInfo.GetCultureInfo("ru-RU"),
					DateTimeStyles.AssumeLocal, out var dt))
				{
					purchase = dt.ToUniversalTime();
				}
				else
				{
					errors.Add($"Не удалось распарсить дату: '{combined}'");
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

			// 3) Найти все названия товаров (td с class="pr_name") и соответствующие строки pr_money
			var prNamePattern = new Regex(@"<td[^>]*class\s*=\s*[""']pr_name[""'][^>]*>(.*?)</td>", RegexOptions.Singleline | RegexOptions.IgnoreCase);
			var prMoneyPattern = new Regex(
				@"<tr[^>]*class\s*=\s*[""']pr_money[""'][^>]*>.*?" +                                // tr.pr_money
				@"<td[^>]*class\s*=\s*[""']money[""'][^>]*>\s*([\d\s\u00A0,\.]+)\s*</td>.*?" +     // price (first money td)
				@"<td[^>]*class\s*=\s*[""']money[""'][^>]*>\s*×\s*</td>.*?" +                      // × cell
				@"<td[^>]*class\s*=\s*[""']money[""'][^>]*>\s*([\d\s\u00A0,\.]+)\s*(?:шт\.|шт|шт)?\s*</td>.*?" + // qty
				@"<td[^>]*class\s*=\s*[""']pr_total[""'][^>]*>\s*([\d\s\u00A0,\.]+)\s*</td>",      // total
				RegexOptions.Singleline | RegexOptions.IgnoreCase);

			var prNameMatches = prNamePattern.Matches(decoded);
			foreach (Match nameMatch in prNameMatches)
			{
				try
				{
					var rawHtmlName = nameMatch.Groups[1].Value;
					var rawNameText = StripTags(rawHtmlName).Trim();
					rawNameText = Regex.Replace(rawNameText, @"^\s*\d+\.\s*", "");

					int startPos = nameMatch.Index + nameMatch.Length;
					var slice = decoded.Substring(startPos);
					var moneyMatch = prMoneyPattern.Match(slice);
					string price = "", qty = "", total = "";

					if (moneyMatch.Success)
					{
						price = NormalizeNumber(moneyMatch.Groups[1].Value);
						qty = NormalizeNumber(moneyMatch.Groups[2].Value);
						total = NormalizeNumber(moneyMatch.Groups[3].Value);
					}
					else
					{
						var fallback = Regex.Match(slice, @"([\d\s\u00A0,\.]+)\s*</td>.*?×.*?([\d\s\u00A0,\.]+).*?pr_total.*?([\d\s\u00A0,\.]+)", RegexOptions.Singleline | RegexOptions.IgnoreCase);
						if (fallback.Success)
						{
							price = NormalizeNumber(fallback.Groups[1].Value);
							qty = NormalizeNumber(fallback.Groups[2].Value);
							total = NormalizeNumber(fallback.Groups[3].Value);
						}
						else
						{
							errors.Add($"Не найдены данные для товара '{rawNameText}'");
							continue;
						}
					}

					if (!TryParseMoney(price, out var priceValue))
					{
						errors.Add($"Некорректная цена '{price}' для товара '{rawNameText}'");
						continue;
					}
					if (!double.TryParse(qty, NumberStyles.Any, CultureInfo.InvariantCulture, out var qtyValue))
					{
						errors.Add($"Некорректное количество '{qty}' для товара '{rawNameText}'");
						continue;
					}
					if (!TryParseMoney(total, out var totalValue))
					{
						errors.Add($"Некорректная сумма '{total}' для товара '{rawNameText}'");
						continue;
					}

					receipt.Items.Add(new ReceiptItemEntity
					{
						ReceiptEntityId = receipt.Id,
						RawName = rawNameText,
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
	// Удалить html-теги и лишние пробелы
	private static string StripTags(string input)
	{
		if (string.IsNullOrEmpty(input)) return "";
		var noTags = Regex.Replace(input, "<.*?>", " ");
		noTags = Regex.Replace(noTags, @"\s+", " ");
		return noTags.Trim();
	}

	// Нормализовать числа: убрать пробелы разделителя тысяч, заменить запятую на точку
	private static string NormalizeNumber(string s)
	{
		if (string.IsNullOrWhiteSpace(s)) return "";
		s = s.Replace("\u00A0", " "); // NBSP
									  // убрать все пробелы внутри числа
		s = s.Trim();
		s = Regex.Replace(s, @"\s+", "");
		// заменить запятую на точку
		s = s.Replace(',', '.');
		return s;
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
