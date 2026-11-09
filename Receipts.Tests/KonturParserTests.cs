using Receipts.Parsers;
using Receipts.Tests.Helpers;
using Receipts.Tests.Models;

namespace Receipts.Tests;

public class KonturParserTests
{
	public const string Kontur = "Kontur";
	public static IEnumerable<object[]> TestCases() => FixtureLoader.GetTestCases(Kontur);

	[Theory]
	[MemberData(nameof(TestCases))]
	public void Parse_Should_Match_Expected(string htmlFile, string expectedFile)
	{
		var html = FixtureLoader.LoadHtml(Kontur, htmlFile);
		var expected = FixtureLoader.LoadJson<TestReceipt>(Kontur, expectedFile);

		var parser = new KonturParser();
		var actual = parser.Parse(html).ToTestReceipt();

		actual.ShouldMatch(expected);
	}
}
