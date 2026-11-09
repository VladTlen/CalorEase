using Receipts.Parsers;
using Receipts.Tests.Helpers;
using Receipts.Tests.Models;

namespace Receipts.Tests;

public class LifeMartParserTests
{
	public const string LifeMart = "LifeMart";
	public static IEnumerable<object[]> TestCases() => FixtureLoader.GetTestCases(LifeMart);

	[Theory]
	[MemberData(nameof(TestCases))]
	public void Parse_Should_Match_Expected(string htmlFile, string expectedFile)
	{
		var html = FixtureLoader.LoadHtml(LifeMart, htmlFile);
		var expected = FixtureLoader.LoadJson<TestReceipt>(LifeMart, expectedFile);

		var parser = new LifeMartParser();
		var actual = parser.Parse(html).ToTestReceipt();

		actual.ShouldMatch(expected);
	}
}
