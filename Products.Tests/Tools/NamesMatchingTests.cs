using Products.Tests.Helpers;

namespace Products.Tests.Tools;

[Trait("Category", "manual")]
public class NamesMatchingTests
{
	[Fact]
	public void GenerateMatcherReport()
	{
		var fixturesPath = Path.Combine(
			AppContext.BaseDirectory,
			"Fixtures");

		var generator = new MatcherReportGenerator(
			inputJsonPath: Path.Combine(fixturesPath, "ProductNamesExpected.json"),
			referenceJsonPath: Path.Combine(fixturesPath, "ProductNamesReference.json"),
			outputTxtPath: Path.Combine(fixturesPath, "MatcherReport.txt"),
			threshold: 65);
		generator.GenerateReport();

		// Проверяем, что файл создан
		Assert.True(File.Exists(Path.Combine(fixturesPath, "MatcherReport.txt")));
	}
}
