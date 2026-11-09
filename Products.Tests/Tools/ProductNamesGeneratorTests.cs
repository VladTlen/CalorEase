using Products.Tests.Models;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Products.Tests.Tools;

[Trait("Category", "manual")]
public class ProductNamesGeneratorTests
{
	//[Fact]
	//public void Generate_ProductNames_Fixture()
	//{
	//	var receiptsFixturesPath = Path.Combine(
	//		AppContext.BaseDirectory,
	//		"Fixtures",
	//		"Receipts");

	//	var productNames = new HashSet<string>();

	//	var jsonFiles = Directory.GetFiles(
	//		receiptsFixturesPath,
	//		"*.expected.json",
	//		SearchOption.AllDirectories);

	//	foreach (var jsonFile in jsonFiles)
	//	{
	//		var json = File.ReadAllText(jsonFile);

	//		var receipt = JsonSerializer.Deserialize<Receipt>(json,
	//			new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
	//			?? throw new InvalidOperationException(
	//				$"Cannot deserialize {jsonFile}");

	//		foreach (var item in receipt.Items)
	//		{
	//			if (!string.IsNullOrWhiteSpace(item.RawName))
	//			{
	//				productNames.Add(item.RawName.Trim());
	//			}
	//		}
	//	}

	//	var result = productNames
	//		.OrderBy(x => x)
	//		.Select(x => new ProductNameFixture
	//		{
	//			RawName = x
	//		})
	//		.ToList();

	//	var outputPath = Path.Combine(
	//		AppContext.BaseDirectory,
	//		"Fixtures",
	//		"ProductNames.json");

	//	var options = new JsonSerializerOptions
	//	{
	//		WriteIndented = true,
	//		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	//	};

	//	File.WriteAllText(
	//		outputPath,
	//		JsonSerializer.Serialize(result, options));
	//}
}
