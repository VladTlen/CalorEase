using Application.Interfaces.Services;
using Receipts.Parsers;
using Receipts.Tests.Helpers;
using System.Text;

namespace Receipts.Tests.Tools;

[Trait("Category", "manual")]
public class ReceiptFixtureGeneratorTests
{
	[Fact]
	public void Generate_Pyaterochka_Receipt()
	{
		var html = FixtureLoader.LoadHtml(
			"Pyaterochka",
			"xxxx-mm-dd-hh-mm.html");

		var parser = new PyaterochkaParser();

		var receipt = parser.Parse(html);

		var path = Path.Combine(
			AppContext.BaseDirectory,
			"Fixtures",
			"Pyaterochka",
			"xxxx-mm-dd-hh-mm.expected.json");

		ReceiptSerializer.SaveToFile(receipt.ToTestReceipt(), path);
	}

	[Fact]
	public void Generate_Kontur_Receipts()
	{
		GenerateReceipts(
			"Kontur",
			new KonturParser());
	}

	[Fact]
	public void Generate_LifeMart_Receipts()
	{
		GenerateReceipts(
			"LifeMart",
			new LifeMartParser());
	}

	[Fact]
	public void Generate_Pyaterochka_Receipts()
	{
		GenerateReceipts(
			"Pyaterochka",
			new PyaterochkaParser());
	}
	private static void GenerateReceipts<TParser>(
	string shopName,
	TParser parser,
	Func<string, string>? cleaner = null)
	where TParser : IReceiptParser
	{
		var fixturesPath = Path.Combine(
			AppContext.BaseDirectory,
			"Fixtures",
			shopName);

		var htmlFiles = Directory.GetFiles(fixturesPath, "*.html");

		foreach (var htmlFile in htmlFiles)
		{
			var html = File.ReadAllText(htmlFile);
			var cleanedHtml = html;
			if (cleaner is not null)
			{
				cleanedHtml = cleaner(html);
			}

			var receipt = parser.Parse(cleanedHtml);

			var expectedPath = Path.ChangeExtension(
				htmlFile,
				"expected.json");

			if (File.Exists(expectedPath))
			{
				continue;
			}

			ReceiptSerializer.SaveToFile(
				receipt.ToTestReceipt(),
				expectedPath);
		}
	}


	private static void GenerateReceiptsForAI<TParser>(
		string shopName,
		TParser parser,
		Func<string, string>? cleaner = null)
		where TParser : IReceiptParser
	{
		var fixturesPath = Path.Combine(
			AppContext.BaseDirectory,
			"Fixtures",
			shopName);

		var htmlFiles = Directory.GetFiles(fixturesPath, "*.html");

		var sb = new StringBuilder();

		foreach (var htmlFile in htmlFiles)
		{
			var html = File.ReadAllText(htmlFile);
			if (cleaner is not null)
				html = cleaner(html);

			var receipt = parser.Parse(html);

			sb.AppendLine($"Filename: {Path.GetFileName(htmlFile)}");
			sb.AppendLine($"PurchaseDateTime: {receipt.PurchaseAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? "null"}");
			sb.AppendLine("Items:");

			if (receipt.Items.Count == 0)
			{
				sb.AppendLine("  (no items)");
			}
			else
			{
				foreach (var item in receipt.Items)
				{
					sb.AppendLine($"  RawName: {item.RawName}");
					sb.AppendLine($"    Price: {item.Price}");
					sb.AppendLine($"    Quantity: {item.Quantity}");
					sb.AppendLine($"    TotalPrice: {item.Sum}");
					sb.AppendLine(); // пустая строка между товарами
				}
			}

			// Разделитель между чеками
			sb.AppendLine(new string('-', 80));
		}

		var outputPath = Path.Combine(fixturesPath, "all_receipts.txt");
		File.WriteAllText(outputPath, sb.ToString());
	}
}
