using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using HtmlAgilityPack;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Receipts.Parsers;

public class PyaterochkaParser : IReceiptParser
{
	public string Version => "1.0";
	public string Sender => "ofdreceipt@beeline.ru";

	public ReceiptEntity Parse(string text, CancellationToken ct = default)
	{
		var doc = new HtmlDocument();
		doc.LoadHtml(text);

		var receipt = new ReceiptEntity
		{
			PurchaseAt = ParseDateTime(doc),
			StoreName = ParseStoreName(doc),
			Status = ProcessingStatus.Parsed
		};

		var (items, errors) = ParseItems(doc);
		if (!string.IsNullOrEmpty(errors))
		{
			receipt.Status = ProcessingStatus.Failed;
			receipt.ErrorMessage = errors;
		}

		foreach (var item in items)
		{
			item.ReceiptEntityId = receipt.Id; // связь проставляем здесь
			receipt.Items.Add(item);
		}

		return receipt;
	}

	private static string? ParseStoreName(HtmlDocument doc)
	{
		var text = doc.DocumentNode.InnerText ?? "";
		if (Regex.IsMatch(text, @"Пят[её]рочка", RegexOptions.IgnoreCase))
			return "Пятёрочка";

		return null;
	}

	private DateTime? ParseDateTime(HtmlDocument doc)
	{
		try
		{
			var dateLabelNode = doc.DocumentNode.SelectSingleNode("//*[contains(text(),'Дата | Время')]");
			if (dateLabelNode == null)
				return null;

			var tr = dateLabelNode.Ancestors("tr").FirstOrDefault();
			if (tr == null)
				return null;

			var tds = tr.SelectNodes(".//td");
			if (tds == null || tds.Count < 2)
				return null;

			int labelIndex = -1;
			for (int i = 0; i < tds.Count; i++)
			{
				if (tds[i].InnerText.Contains("Дата | Время"))
				{
					labelIndex = i;
					break;
				}
			}

			if (labelIndex == -1 || labelIndex + 1 >= tds.Count)
				return null;

			string dateText = tds[labelIndex + 1].InnerText.Trim();
			string[] formats = { "dd.MM.yyyy | HH:mm", "dd.MM.yyyy | HH:mm:ss" };
			if (DateTime.TryParseExact(dateText, formats, CultureInfo.InvariantCulture,
				DateTimeStyles.None, out var dt))
			{
				return dt.ToUniversalTime();
			}

			return null;
		}
		catch
		{
			return null;
		}
	}

	private (List<ReceiptItemEntity> Items, string Errors) ParseItems(HtmlDocument doc)
	{
		var items = new List<ReceiptItemEntity>();
		var errorMessages = new List<string>();
		var allTrs = doc.DocumentNode.SelectNodes("//tr");
		if (allTrs == null || allTrs.Count == 0)
		{
			return (items, "No rows found");
		}

		var itemNumberRegex = new Regex(@"^\s*(\d+)\s*[\.\s]+", RegexOptions.Compiled);

		string? lastNumber = null;
		ReceiptItemEntity? currentItem = null;

		foreach (var tr in allTrs)
		{
			string text = tr.InnerText.Trim();
			if (string.IsNullOrEmpty(text))
				continue;

			var match = itemNumberRegex.Match(text);
			bool hasNumber = match.Success;
			string? number = hasNumber ? match.Groups[1].Value : null;

			if (hasNumber)
			{
				if (number != lastNumber)
				{
					// Завершаем предыдущий товар
					if (currentItem != null && currentItem.Price.HasValue)
					{
						items.Add(currentItem);
					}

					// Извлекаем название: всё после номера до первого маркера данных
					string rawName = text.Substring(match.Length).Trim();
					int dataIdx = rawName.IndexOf("Цена");
					if (dataIdx == -1) dataIdx = rawName.IndexOf("Сумма");
					if (dataIdx == -1) dataIdx = rawName.IndexOf("=");
					if (dataIdx > 0)
						rawName = rawName.Substring(0, dataIdx).Trim();

					rawName = Regex.Replace(rawName, @"\s+", " ");

					currentItem = new ReceiptItemEntity { RawName = rawName };
					lastNumber = number;

					// Если текущая строка уже содержит данные, извлекаем их
					if (text.Contains("Цена") || text.Contains("Сумма") || text.Contains("="))
					{
						ExtractDataFromLine(text, currentItem, errorMessages);
					}
				}
				else
				{
					// Тот же номер — возможно, строка с данными
					if (currentItem != null)
					{
						ExtractDataFromLine(text, currentItem, errorMessages);
					}
				}
			}
			else
			{
				// Строка без номера — возможно, данные для текущего товара
				if (currentItem != null && (text.Contains("Цена") || text.Contains("Сумма") || text.Contains("=")))
				{
					ExtractDataFromLine(text, currentItem, errorMessages);
				}
			}
		}

		// Добавляем последний товар
		if (currentItem != null && currentItem.Price.HasValue)
		{
			items.Add(currentItem);
		}

		var errors = errorMessages.Count > 0 ? string.Join("; ", errorMessages) : string.Empty;
		return (items, errors);
	}

	private void ExtractDataFromLine(string text, ReceiptItemEntity item, List<string> errors)
	{
		// Цена
		var priceMatch = Regex.Match(text, @"Цена\s*\*\s*Кол\s+([\d\.]+)");
		if (priceMatch.Success)
		{
			if (TryParseMoney(priceMatch.Groups[1].Value, out var price))
				item.Price = price;
			else
				errors.Add($"Некорректная цена: '{priceMatch.Groups[1].Value}' для товара '{item.RawName}'");
		}

		// Количество
		var qtyMatch = Regex.Match(text, @"Цена\s*\*\s*Кол\s+[\d\.]+\s+([\d\.]+\s*[а-яА-Яa-zA-Z\.]+)");
		if (qtyMatch.Success)
		{
			var qtyStr = qtyMatch.Groups[1].Value.Trim();
			if (TryParseQuantity(qtyStr, out var quantity, out var unit))
			{
				item.Quantity = quantity;
				item.QuantityUnit = unit;
			}
			else
			{
				errors.Add($"Некорректное количество: '{qtyStr}' для товара '{item.RawName}'");
			}
		}

		// Сумма
		var sumMatch = Regex.Match(text, @"Сумма\s+([\d\.]+)");
		if (sumMatch.Success)
		{
			if (TryParseMoney(sumMatch.Groups[1].Value, out var sum))
				item.Sum = sum;
			else
				errors.Add($"Некорректная сумма: '{sumMatch.Groups[1].Value}' для товара '{item.RawName}'");
		}

		// Альтернативный формат: "число * число = число"
		if (!item.Price.HasValue || !item.Quantity.HasValue || !item.Sum.HasValue)
		{
			var alt = Regex.Match(text, @"([\d\.]+)\s*\*\s*([\d\.]+\s*[а-яА-Яa-zA-Z\.]+)\s*=\s*([\d\.]+)");
			if (alt.Success)
			{
				if (TryParseMoney(alt.Groups[1].Value, out var price))
					item.Price = price;
				if (TryParseQuantity(alt.Groups[2].Value.Trim(), out var quantity, out var unit))
				{
					item.Quantity = quantity;
					item.QuantityUnit = unit;
				}
				if (TryParseMoney(alt.Groups[3].Value, out var sum))
					item.Sum = sum;
			}
		}

		// Если данные всё ещё пустые, ищем просто числа с единицами
		if (!item.Price.HasValue || !item.Quantity.HasValue)
		{
			var simple = Regex.Match(text, @"([\d\.]+)\s+([\d\.]+\s*[а-яА-Яa-zA-Z\.]+)");
			if (simple.Success)
			{
				if (TryParseMoney(simple.Groups[1].Value, out var price))
					item.Price = price;
				if (TryParseQuantity(simple.Groups[2].Value.Trim(), out var quantity, out var unit))
				{
					item.Quantity = quantity;
					item.QuantityUnit = unit;
				}
			}
		}
	}

	private bool TryParseMoney(string value, out long result)
	{
		result = 0;
		if (string.IsNullOrWhiteSpace(value))
			return false;

		// Заменяем запятую на точку
		value = value.Replace(',', '.');
		if (!double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var d))
			return false;

		result = (long)Math.Round(d * 100); // рубли → копейки
		return true;
	}

	private bool TryParseQuantity(string value, out double result, out string? unit)
	{
		result = 0;
		unit = null;
		if (string.IsNullOrWhiteSpace(value))
			return false;

		// Ищем число и единицу
		var match = Regex.Match(value, @"([\d\.]+)\s*([а-яА-Яa-zA-Z\.]+)?");
		if (!match.Success)
			return false;

		if (!double.TryParse(match.Groups[1].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var qty))
			return false;

		result = qty;
		unit = match.Groups[2].Success ? match.Groups[2].Value.Trim()?.TrimEnd('.') : null;
		return true;
	}
}