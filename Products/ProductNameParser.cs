using System.Globalization;
using System.Text.RegularExpressions;

namespace Products;

internal enum PackageDimension
{
	None,
	Gram,
	Milliliter,
	Piece
}

internal sealed record ProductNameInfo(
	string Normalized,
	string BaseName,
	double? FatPercent,
	double? PackageSize,
	PackageDimension PackageDimension);

internal static class ProductNameParser
{
	private static readonly Regex PackageRegex = new(
		@"(?<![\d.,])(?<value>\d+(?:[.,]\d+)?)\s*(?<unit>кг|г|мл|л|kg|g|ml|l|шт)\b",
		RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex FatRegex = new(
		@"(?<![\d.,])(?<value>\d+(?:[.,]\d+)?)\s*%",
		RegexOptions.Compiled);

	private static readonly Regex NoiseRegex = new(
		@"\b(?:фас|фасованный|вес|весовой|охл|охлажд|охлажденный|зам|заморож|замороженный|стер|стерилизованный|пастер|пастеризованный|ультрапастер|ультрапастеризованный|ж/б|п/э|пленка|пакет|бут|бутылка|уп|упаковка|вак|нарезка|нарез|порц|порция)\b\.?",
		RegexOptions.IgnoreCase | RegexOptions.Compiled);

	public static ProductNameInfo Parse(string normalizedName)
	{
		var package = ParsePackage(normalizedName);
		var fat = ParseFat(normalizedName);

		var baseName = PackageRegex.Replace(normalizedName, " ");
		baseName = FatRegex.Replace(baseName, " ");
		baseName = NoiseRegex.Replace(baseName, " ");
		baseName = Regex.Replace(baseName, @"[%.,;:]+", " ");
		baseName = Regex.Replace(baseName, @"\s+", " ").Trim().ToLowerInvariant();

		return new ProductNameInfo(
			normalizedName.Trim().ToLowerInvariant(),
			baseName,
			fat,
			package.Size,
			package.Dimension);
	}

	private static (double? Size, PackageDimension Dimension) ParsePackage(string value)
	{
		var matches = PackageRegex.Matches(value);
		if (matches.Count == 0)
			return (null, PackageDimension.None);

		var match = matches[^1];
		if (!double.TryParse(
				match.Groups["value"].Value.Replace(',', '.'),
				NumberStyles.Any,
				CultureInfo.InvariantCulture,
				out var amount))
			return (null, PackageDimension.None);

		var unit = match.Groups["unit"].Value.ToLowerInvariant();
		return unit switch
		{
			"кг" or "kg" => (amount * 1000, PackageDimension.Gram),
			"г" or "g" => (amount, PackageDimension.Gram),
			"л" or "l" => (amount * 1000, PackageDimension.Milliliter),
			"мл" or "ml" => (amount, PackageDimension.Milliliter),
			"шт" => (amount, PackageDimension.Piece),
			_ => (null, PackageDimension.None)
		};
	}

	private static double? ParseFat(string value)
	{
		var matches = FatRegex.Matches(value);
		if (matches.Count == 0)
			return null;

		return double.TryParse(
			matches[^1].Groups["value"].Value.Replace(',', '.'),
			NumberStyles.Any,
			CultureInfo.InvariantCulture,
			out var fat)
			? fat
			: null;
	}
}
