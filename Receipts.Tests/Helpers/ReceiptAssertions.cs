using FluentAssertions;
using Receipts.Tests.Models;

namespace Receipts.Tests.Helpers;

public static class ReceiptAssertions
{
	public static void ShouldMatch(
		this TestReceipt actual,
		TestReceipt expected)
	{
		actual.Should().BeEquivalentTo(
			expected,
			options => options.WithStrictOrdering());
	}
}