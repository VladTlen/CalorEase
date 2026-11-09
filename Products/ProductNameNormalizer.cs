using Application.Interfaces.Services;
using System.Text.RegularExpressions;

namespace Products;

public class ProductNameNormalizer : IProductNameNormalizer
{
	public string Normalize(string rawName)
	{
		if (string.IsNullOrWhiteSpace(rawName))
			return rawName;

		// 1. Удаляем префиксы [M+], [M], [M-]
		rawName = Regex.Replace(rawName, @"\[\s*[МM]\s*[+\-]?\s*\]\s*", "", RegexOptions.IgnoreCase);

		// 2. Заменяем безопасные сокращения
		foreach (var kv in _abbreviations)
		{
			rawName = Regex.Replace(rawName, $@"\b{Regex.Escape(kv.Key)}\b", kv.Value, RegexOptions.IgnoreCase);
			rawName = Regex.Replace(rawName, $@"{Regex.Escape(kv.Key)}\.", kv.Value, RegexOptions.IgnoreCase);
		}

		// 3. Унифицируем единицы измерения: добавляем пробел перед г, кг, л, мл, шт
		rawName = Regex.Replace(rawName, @"(\d+)\s*(г|кг|л|мл|шт)", "$1 $2", RegexOptions.IgnoreCase);

		// 4. Удаляем точку в конце
		rawName = Regex.Replace(rawName, @"\.$", "");

		// 5. Схлопываем пробелы
		rawName = Regex.Replace(rawName, @"\s+", " ").Trim();

		return rawName;
	}

	private static readonly Dictionary<string, string> _abbreviations = new()
	{
		{ "б/л", "безлактозное" },
		{ "паст.", "пастеризованное" },
		{ "паст", "пастеризованное" },
		{ "у/п", "ультрапастеризованное" },
		{ "св-гов.", "свинина-говядина" },
		{ "св-гов", "свинина-говядина" },
		{ "мол.", "молоко" },
		{ "мол", "молоко" },
		{ "слив.", "сливки" },
		{ "слив", "сливки" },
		{ "пит.", "питьевое" },
		{ "пит", "питьевое" },
		{ "охл.", "охлаждённое" },
		{ "охл", "охлаждённое" },
		{ "с/с", "собственный сок" },
		{ "н/п", "натуральный" },
		{ "в/с", "высший сорт" },
		{ "в/к", "вакуумная упаковка" },
		{ "б/к", "без кости" },
		{ "вар.", "вареная" },
		{ "вар", "вареная" },
		{ "коп.", "копчёная" },
		{ "коп", "копчёная" },
		{ "к/с", "куриный" },
		{ "б/а", "безалкогольное" }
	};
}