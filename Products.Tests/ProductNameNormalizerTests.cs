using Products.Tests.Models;
using System.Text.Json;

namespace Products.Tests;

public class ProductNameNormalizerTests
{
	[Fact]
	public void Normalize_ShouldMatchExpected()
	{
		var fixturesPath = Path.Combine(
			AppContext.BaseDirectory,
			"Fixtures");

		// Загружаем актуальные и ожидаемые данные
		var actualJson = File.ReadAllText(Path.Combine(fixturesPath, "ProductRawNames.json"));
		var expectedJson = File.ReadAllText(Path.Combine(fixturesPath, "ProductNamesExpected.json"));

		var actualItems = JsonSerializer.Deserialize<List<ProductNameFixture>>(actualJson);
		var expectedItems = JsonSerializer.Deserialize<List<ProductNameFixture>>(expectedJson);

		Assert.NotNull(actualItems);
		Assert.NotNull(expectedItems);
		Assert.Equal(actualItems.Count, expectedItems.Count);

		var normalizer = new ProductNameNormalizer();
		var errors = new List<string>();

		for (int i = 0; i < actualItems.Count; i++)
		{
			var normalized = normalizer.Normalize(actualItems[i].RawName);
			var expected = expectedItems[i].RawName;

			if (!string.Equals(normalized, expected, StringComparison.OrdinalIgnoreCase))
			{
				errors.Add($"Index {i}: '{actualItems[i].RawName}' -> normalized: '{normalized}', expected: '{expected}'");
			}
		}

		if (errors.Any())
		{
			Assert.Fail($"Нормализация не совпадает с ожидаемой:\n{string.Join("\n", errors)}");
		}
	}
}
