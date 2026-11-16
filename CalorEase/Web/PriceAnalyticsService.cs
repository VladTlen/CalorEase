using Domain.Entities;
using Domain.Enums;
using Infrastucture.Data;
using Microsoft.EntityFrameworkCore;

namespace CalorEase.Web;

public sealed class PriceAnalyticsService(
	CalorEaseDbContext db,
	CurrentUserService currentUser)
{
	public async Task<PriceAnalyticsData> LoadAsync(
		DateOnly from,
		DateOnly to,
		CancellationToken ct = default)
	{
		var user = await currentUser.GetUserAsync(ct);
		if (user?.GroupId is null)
			return new PriceAnalyticsData { From = from, To = to };

		var observations = await LoadObservationsAsync(user.GroupId.Value, from, to, ct);
		var groups = observations
			.GroupBy(x => new { x.ProductId, x.Dimension })
			.ToList();

		var movements = groups
			.Select(BuildMovement)
			.Where(x => x is not null)
			.Select(x => x!)
			.ToList();

		var risers = movements
			.Where(x => x.ChangePercent > 0)
			.OrderByDescending(x => x.ChangePercent)
			.Take(6)
			.ToList();

		var fallers = movements
			.Where(x => x.ChangePercent < 0)
			.OrderBy(x => x.ChangePercent)
			.Take(6)
			.ToList();

		var largestSpread = movements
			.Where(x => x.MinPrice > 0 && x.MaxPrice > x.MinPrice)
			.OrderByDescending(x => (x.MaxPrice - x.MinPrice) / x.MinPrice)
			.Take(6)
			.ToList();

		var storeComparisons = BuildStoreComparisons(observations);
		var today = DateOnly.FromDateTime(DateTime.Now);
		var currentFrom = new DateOnly(today.Year, today.Month, 1);
		var previousTo = currentFrom.AddDays(-1);
		var previousFrom = new DateOnly(previousTo.Year, previousTo.Month, 1);
		var basket = await BuildBasketAsync(
			user.GroupId.Value,
			currentFrom,
			today,
			previousFrom,
			previousTo,
			ct);

		return new PriceAnalyticsData
		{
			From = from,
			To = to,
			ProductsWithHistory = movements.Count,
			ObservationsCount = observations.Count,
			ProductOptions = groups
				.Select(g => new ProductPriceOption
				{
					ProductId = g.Key.ProductId,
					ProductName = g.First().ProductName,
					Dimension = g.Key.Dimension,
					DimensionLabel = DimensionLabel(g.Key.Dimension)
				})
				.OrderBy(x => x.ProductName)
				.ThenBy(x => x.DimensionLabel)
				.ToList(),
			Risers = risers,
			Fallers = fallers,
			LargestSpread = largestSpread,
			StoreComparisons = storeComparisons,
			Basket = basket
		};
	}

	public async Task<ProductPriceHistory?> GetProductHistoryAsync(
		Guid productId,
		PriceDimension dimension,
		DateOnly from,
		DateOnly to,
		CancellationToken ct = default)
	{
		var user = await currentUser.GetUserAsync(ct);
		if (user?.GroupId is null)
			return null;

		var observations = await LoadObservationsAsync(user.GroupId.Value, from, to, ct);
		var filtered = observations
			.Where(x => x.ProductId == productId && x.Dimension == dimension)
			.OrderBy(x => x.PurchaseAt)
			.ToList();

		if (filtered.Count == 0)
			return null;

		var first = filtered[0];
		var last = filtered[^1];
		return new ProductPriceHistory
		{
			ProductId = productId,
			ProductName = last.ProductName,
			DimensionLabel = DimensionLabel(dimension),
			Observations = filtered,
			LastPrice = last.UnitPrice,
			MinPrice = filtered.Min(x => x.UnitPrice),
			MaxPrice = filtered.Max(x => x.UnitPrice),
			AveragePrice = filtered.Average(x => x.UnitPrice),
			ChangePercent = first.UnitPrice > 0
				? (last.UnitPrice - first.UnitPrice) / first.UnitPrice * 100
				: 0
		};
	}

	private async Task<List<PriceObservation>> LoadObservationsAsync(
		Guid groupId,
		DateOnly from,
		DateOnly to,
		CancellationToken ct)
	{
		var accountIds = await db.EmailAccounts
			.Where(x => x.GroupId == groupId)
			.Select(x => x.Id)
			.ToListAsync(ct);

		var fromUtc = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();
		var toExclusive = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();

		var items = await db.ReceiptItems
			.AsNoTracking()
			.Include(x => x.Product)
			.Include(x => x.Receipt)
			.Where(x => !x.Receipt.IsDeleted
				&& accountIds.Contains(x.Receipt.EmailAccountId)
				&& x.Receipt.PurchaseAt >= fromUtc
				&& x.Receipt.PurchaseAt < toExclusive)
			.ToListAsync(ct);

		var result = new List<PriceObservation>();
		foreach (var item in items)
		{
			if (item.Product is null || item.Quantity is not > 0 || item.Receipt.PurchaseAt is null)
				continue;

			if (!TryNormalizePrice(item, item.Product, out var observation))
				continue;

			result.Add(new PriceObservation
			{
				ProductId = item.Product.Id,
				ProductName = item.Product.DisplayName,
				Dimension = observation.Dimension,
				QuantityBase = observation.QuantityBase,
				UnitPrice = observation.UnitPrice,
				Total = observation.Total,
				PurchaseAt = item.Receipt.PurchaseAt.Value.ToLocalTime(),
				StoreName = string.IsNullOrWhiteSpace(item.Receipt.StoreName)
					? "Магазин не определён"
					: item.Receipt.StoreName
			});
		}

		return result;
	}

	private static bool TryNormalizePrice(
		ReceiptItemEntity item,
		ProductEntity product,
		out NormalizedPrice result)
	{
		result = default;
		if (item.Quantity is not > 0)
			return false;

		var quantity = item.Quantity.Value;
		var total = item.Sum is > 0
			? item.Sum.Value / 100.0
			: (item.Price ?? 0) * quantity / 100.0;
		if (total <= 0)
			return false;

		var unit = (item.QuantityUnit ?? "").Trim().ToLowerInvariant().TrimEnd('.');
		switch (unit)
		{
			case "кг":
				result = new NormalizedPrice(PriceDimension.Mass, quantity, total / quantity, total);
				return true;
			case "г":
			{
				var kg = quantity / 1000.0;
				result = new NormalizedPrice(PriceDimension.Mass, kg, total / kg, total);
				return true;
			}
			case "л":
				result = new NormalizedPrice(PriceDimension.Volume, quantity, total / quantity, total);
				return true;
			case "мл":
			{
				var liters = quantity / 1000.0;
				result = new NormalizedPrice(PriceDimension.Volume, liters, total / liters, total);
				return true;
			}
			case "шт":
			case "":
				return TryNormalizePieces(quantity, total, product, out result);
			default:
				return false;
		}
	}

	private static bool TryNormalizePieces(
		double quantity,
		double total,
		ProductEntity product,
		out NormalizedPrice result)
	{
		result = default;
		if (product.UnitSize is > 0)
		{
			if (product.DefaultUnit is UnitSizeType.Milliliter or UnitSizeType.Liter)
			{
				var liters = quantity * product.UnitSize.Value / 1000.0;
				if (liters > 0)
				{
					result = new NormalizedPrice(PriceDimension.Volume, liters, total / liters, total);
					return true;
				}
			}
			else
			{
				var kg = quantity * product.UnitSize.Value / 1000.0;
				if (kg > 0)
				{
					result = new NormalizedPrice(PriceDimension.Mass, kg, total / kg, total);
					return true;
				}
			}
		}

		result = new NormalizedPrice(PriceDimension.Piece, quantity, total / quantity, total);
		return true;
	}

	private static PriceMovement? BuildMovement(IEnumerable<PriceObservation> group)
	{
		var ordered = group.OrderBy(x => x.PurchaseAt).ToList();
		if (ordered.Count < 2)
			return null;

		var first = ordered[0];
		var last = ordered[^1];
		var change = last.UnitPrice - first.UnitPrice;
		return new PriceMovement
		{
			ProductId = last.ProductId,
			ProductName = last.ProductName,
			DimensionLabel = DimensionLabel(last.Dimension),
			FirstPrice = first.UnitPrice,
			LastPrice = last.UnitPrice,
			MinPrice = ordered.Min(x => x.UnitPrice),
			MaxPrice = ordered.Max(x => x.UnitPrice),
			ChangeAbs = change,
			ChangePercent = first.UnitPrice > 0 ? change / first.UnitPrice * 100 : 0,
			FirstDate = first.PurchaseAt,
			LastDate = last.PurchaseAt,
			Observations = ordered.Count
		};
	}

	private static List<StorePriceComparison> BuildStoreComparisons(
		IReadOnlyCollection<PriceObservation> observations)
	{
		var result = new List<StorePriceComparison>();
		foreach (var group in observations.GroupBy(x => new { x.ProductId, x.Dimension }))
		{
			var stores = group
				.GroupBy(x => x.StoreName)
				.Select(x => new
				{
					Store = x.Key,
					Average = x.Average(y => y.UnitPrice)
				})
				.Where(x => x.Average > 0)
				.OrderBy(x => x.Average)
				.ToList();

			if (stores.Count < 2)
				continue;

			var min = stores[0];
			var max = stores[^1];
			result.Add(new StorePriceComparison
			{
				ProductName = group.First().ProductName,
				DimensionLabel = DimensionLabel(group.Key.Dimension),
				CheapStore = min.Store,
				ExpensiveStore = max.Store,
				MinPrice = min.Average,
				MaxPrice = max.Average,
				DifferencePercent = min.Average > 0 ? (max.Average - min.Average) / min.Average * 100 : 0
			});
		}

		return result
			.Where(x => x.DifferencePercent > 0)
			.OrderByDescending(x => x.DifferencePercent)
			.Take(6)
			.ToList();
	}

	private async Task<BasketComparison?> BuildBasketAsync(
		Guid groupId,
		DateOnly currentFrom,
		DateOnly currentTo,
		DateOnly previousFrom,
		DateOnly previousTo,
		CancellationToken ct)
	{
		var current = await LoadObservationsAsync(groupId, currentFrom, currentTo, ct);
		var previous = await LoadObservationsAsync(groupId, previousFrom, previousTo, ct);
		if (current.Count == 0 || previous.Count == 0)
			return null;

		var currentGroups = current.GroupBy(x => new { x.ProductId, x.Dimension }).ToList();
		var previousGroups = previous
			.GroupBy(x => new { x.ProductId, x.Dimension })
			.ToDictionary(x => x.Key, x => x.ToList());

		var comparable = 0;
		var priceChanges = new List<double>();

		foreach (var group in currentGroups)
		{
			if (!previousGroups.TryGetValue(group.Key, out var previousItems))
				continue;

			var currentQuantity = group.Sum(x => x.QuantityBase);
			var previousQuantity = previousItems.Sum(x => x.QuantityBase);
			if (currentQuantity <= 0 || previousQuantity <= 0)
				continue;

			// Цена за единицу, а не сумма покупки: количество в месяце не должно искажать сравнение.
			var currentUnitPrice = group.Sum(x => x.Total) / currentQuantity;
			var previousUnitPrice = previousItems.Sum(x => x.Total) / previousQuantity;
			if (currentUnitPrice <= 0 || previousUnitPrice <= 0)
				continue;

			comparable++;
			priceChanges.Add((currentUnitPrice - previousUnitPrice) / previousUnitPrice * 100);
		}

		priceChanges.Sort();
		var median = priceChanges.Count == 0
			? 0
			: priceChanges.Count % 2 == 1
				? priceChanges[priceChanges.Count / 2]
				: (priceChanges[priceChanges.Count / 2 - 1] + priceChanges[priceChanges.Count / 2]) / 2;

		return new BasketComparison
		{
			CurrentFrom = currentFrom,
			CurrentTo = currentTo,
			PreviousFrom = previousFrom,
			PreviousTo = previousTo,
			ChangePercent = median,
			ComparableProducts = comparable,
			CurrentProducts = currentGroups.Count
		};
	}

	private static string DimensionLabel(PriceDimension dimension) =>
		dimension switch
		{
			PriceDimension.Mass => "за кг",
			PriceDimension.Volume => "за л",
			PriceDimension.Piece => "за шт",
			_ => ""
		};

	private readonly record struct NormalizedPrice(
		PriceDimension Dimension,
		double QuantityBase,
		double UnitPrice,
		double Total);
}
