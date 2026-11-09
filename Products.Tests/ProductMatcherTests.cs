using Products.Tests.Models;
using System.Text.Json;

namespace Products.Tests;

public class ProductMatcherTests
{
	[Fact]
	public void ValidateMatchBetweenExpectedAndReference()
	{
		var fixturesPath = Path.Combine(AppContext.BaseDirectory, "Fixtures");

		// 1. Загружаем данные
		var expectedJson = File.ReadAllText(Path.Combine(fixturesPath, "ProductNamesExpected.json"));
		var referenceJson = File.ReadAllText(Path.Combine(fixturesPath, "ProductNamesReference.json"));

		var expectedItems = JsonSerializer.Deserialize<List<ProductNameFixture>>(expectedJson);
		var referenceItems = JsonSerializer.Deserialize<List<ProductNameFixture>>(referenceJson);

		Assert.NotNull(expectedItems);
		Assert.NotNull(referenceItems);

		var expectedNormalized = expectedItems.Select(i => i.RawName).ToList();
		var referenceNames = referenceItems.Select(i => i.RawName).ToList();

		// 2. Нормализуем референс (на случай префиксов/сокращений)
		var normalizer = new ProductNameNormalizer();
		var referenceNormalized = referenceNames.Select(n => normalizer.Normalize(n)).Distinct().OrderBy(x => x).ToList();

		// 3. Матчер с порогом 70%
		var matcher = new ProductMatcherOld(referenceNormalized, minSimilarity: 70);

		// 4. Проверяем каждый expected
		var errors = new List<string>();
		var matchedReference = new HashSet<string>();

		foreach (var expected in expectedNormalized)
		{
			var result = matcher.MatchAsync(expected);
			if (result.IsMatched && result.BestMatch != null)
			{
				matchedReference.Add(result.BestMatch);
			}
			else
			{
				errors.Add($"Нет совпадения для '{expected}' (лучший скор: {result.Score})");
			}
		}

		// 5. Если есть ошибки – тест падает
		if (errors.Any())
		{
			Assert.Fail($"Найдены товары без совпадений (порог 70%):\n{string.Join("\n", errors)}");
		}

		// 6. Проверяем, что все референсные названия используются
		var unusedReference = referenceNormalized.Except(matchedReference, StringComparer.OrdinalIgnoreCase).ToList();
		if (unusedReference.Any())
		{
			Console.WriteLine($"\n⚠️ В референсном списке есть названия, которые не были использованы:\n{string.Join("\n", unusedReference)}");
		}

		// 7. Выводим статистику
		Console.WriteLine($"\n✅ Все {expectedNormalized.Count} ожидаемых названий успешно сопоставлены с референсом.");
		Console.WriteLine($"Использовано референсных записей: {matchedReference.Count} из {referenceNormalized.Count}.");
	}
}
