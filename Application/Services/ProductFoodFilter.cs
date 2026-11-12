using Application.Interfaces.Services;

namespace Application.Services;

public sealed class ProductFoodFilter(IProductNameNormalizer normalizer) : IProductFoodFilter
{
	private static readonly string[] NonFoodMarkers =
	[
		"корм",
		"лаком",
		"декоратив",
		"салф",
		"бумага туал",
		"туалет",
		"гель",
		"сред",
		"д/мыт",
		"мытья",
		"посуд",
		"чистящ",
		"стиральн",
		"шампун",
		"косметик",
		"дезодор",
		"зубн",
		"щетк",
		"игруш",
		"батарей",
		"ламп",
		"свеч",
		"пакет",
		"мешок",
		"пленк",
		"фольг",
		"перчат",
		"маск",
		"подгуз",
		"проклад",
		"таблет",
		"наполнит",
		"когтет",
		"поводок",
		"ошейник",
		"носк",
		"колгот",
		"футбол",
		"тряп",
		"губк",
		"контейнер",
		"стакан",
		"крышк",
		"ложк",
		"вилк"
	];

	public bool IsFood(string rawName)
	{
		if (string.IsNullOrWhiteSpace(rawName))
			return false;

		var normalized = normalizer.Normalize(rawName);
		if (string.IsNullOrWhiteSpace(normalized))
			return false;

		return !NonFoodMarkers.Any(marker =>
			normalized.Contains(marker, StringComparison.OrdinalIgnoreCase));
	}
}
