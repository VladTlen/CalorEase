using Receipts.Parsers;
using Receipts.Tests.Helpers;
using Receipts.Tests.Models;

namespace Receipts.Tests;

public class PyaterochkaParserTests
{
	public const string Pyaterochka = "Pyaterochka";
	public static IEnumerable<object[]> TestCases() => FixtureLoader.GetTestCases(Pyaterochka);

	[Theory]
	[MemberData(nameof(TestCases))]
	public void Parse_Should_Match_Expected(string htmlFile, string expectedFile)
	{
		var html = FixtureLoader.LoadHtml(Pyaterochka, htmlFile);
		var expected = FixtureLoader.LoadJson<TestReceipt>(Pyaterochka, expectedFile);

		var parser = new PyaterochkaParser();
		var actual = parser.Parse(html).ToTestReceipt();

		actual.ShouldMatch(expected);
	}
}
