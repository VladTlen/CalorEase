using Application.Services;
using Domain.Entities;
using Infrastucture.Data;
using Microsoft.EntityFrameworkCore;

namespace CalorEase.Web;

public sealed class DashboardService(
	CalorEaseDbContext db,
	CurrentUserService currentUser)
{
	public async Task<DashboardData> LoadAsync(DateOnly month, CancellationToken ct = default)
	{
		var user = await currentUser.GetUserAsync(ct);
		var today = DateOnly.FromDateTime(DateTime.Now);
		var monthStart = new DateOnly(month.Year, month.Month, 1);
		var monthEnd = monthStart.AddMonths(1).AddDays(-1);
		var isCurrent = monthStart.Year == today.Year && monthStart.Month == today.Month;
		var effectiveEnd = isCurrent ? today : monthEnd;
		var elapsedDays = Math.Max(1, effectiveEnd.DayNumber - monthStart.DayNumber + 1);
		var daysInMonth = monthEnd.DayNumber - monthStart.DayNumber + 1;

		if (user?.GroupId is null)
		{
			return new DashboardData
			{
				UserName = user?.DisplayName ?? "Пользователь",
				MonthStart = monthStart,
				DaysInMonth = daysInMonth,
				ElapsedDays = elapsedDays,
				IsCurrentMonth = isCurrent,
				Targets = ReadTargets(user?.Profile)
			};
		}

		var accountIds = await db.EmailAccounts
			.Where(x => x.GroupId == user.GroupId)
			.Select(x => x.Id)
			.ToListAsync(ct);

		var from = monthStart.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();
		var toExclusive = effectiveEnd.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();

		var items = await db.ReceiptItems
			.AsNoTracking()
			.Include(x => x.Product)
			.Include(x => x.Receipt)
			.Where(x => !x.Receipt.IsDeleted
				&& accountIds.Contains(x.Receipt.EmailAccountId)
				&& x.Receipt.PurchaseAt >= from
				&& x.Receipt.PurchaseAt < toExclusive)
			.ToListAsync(ct);

		var totals = new NutritionTotals();
		var daily = Enumerable.Range(0, daysInMonth)
			.Select(i => monthStart.AddDays(i))
			.ToDictionary(d => d, _ => 0d);
		var dailyAmount = daily.Keys.ToDictionary(d => d, _ => 0d);
		var productTotals = new Dictionary<Guid, TopProduct>();
		var categoryTotals = new Dictionary<string, double>();
		var receipts = new HashSet<Guid>();
		var included = 0;
		var unmatched = 0;

		foreach (var item in items)
		{
			receipts.Add(item.ReceiptEntityId);
			var date = DateOnly.FromDateTime(item.Receipt.PurchaseAt!.Value.ToLocalTime());
			var dayAmount = item.Sum is > 0
				? item.Sum.Value / 100.0
				: (item.Price ?? 0) * (item.Quantity ?? 0) / 100.0;
			if (dailyAmount.ContainsKey(date))
				dailyAmount[date] += dayAmount;

			if (item.Product is null)
			{
				unmatched++;
				continue;
			}

			if (item.Product.Kcal is null ||
				!QuantityConverter.TryConvert(item, item.Product, out var amount))
				continue;

			var factor = amount.Value / 100.0;
			var kcal = item.Product.Kcal.Value * factor;
			totals = Add(totals, item.Product, factor);
			included++;

			if (daily.ContainsKey(date))
				daily[date] += kcal;

			var category = item.Product.Category is { Length: > 0 } c
				? c
				: ProductCategoryClassifier.Classify(item.Product.DisplayName);
			categoryTotals[category] = categoryTotals.GetValueOrDefault(category) + kcal;

			if (!productTotals.TryGetValue(item.Product.Id, out var top))
			{
				top = new TopProduct
				{
					Name = item.Product.DisplayName,
					Category = category
				};
				productTotals[item.Product.Id] = top;
			}
			productTotals[item.Product.Id] = new TopProduct
			{
				Name = top.Name,
				Category = top.Category,
				Kcal = top.Kcal + kcal,
				Protein = top.Protein + (item.Product.Protein ?? 0) * factor,
				Fat = top.Fat + (item.Product.Fat ?? 0) * factor,
				Carb = top.Carb + (item.Product.Carb ?? 0) * factor
			};
		}

		var previousStart = monthStart.AddMonths(-1);
		var previousEnd = previousStart.AddMonths(1).AddDays(-1);
		var previous = await LoadTotalsAsync(
			accountIds,
			previousStart,
			previousEnd,
			ct);

		var totalKcal = totals.Kcal;
		var categories = categoryTotals
			.OrderByDescending(x => x.Value)
			.Select(x => new CategoryPoint
			{
				Name = x.Key,
				Kcal = x.Value,
				Share = totalKcal > 0 ? x.Value / totalKcal * 100 : 0
			})
			.ToList();

		return new DashboardData
		{
			UserName = user.DisplayName ?? "Пользователь",
			MonthStart = monthStart,
			DaysInMonth = daysInMonth,
			ElapsedDays = elapsedDays,
			IsCurrentMonth = isCurrent,
			Totals = totals,
			PreviousTotals = previous,
			Targets = ReadTargets(user.Profile),
			Daily = daily.Select(x => new DailyPoint
			{
				Date = x.Key,
				Kcal = x.Value,
				Amount = dailyAmount.GetValueOrDefault(x.Key)
			}).ToList(),
			TopProducts = productTotals.Values.OrderByDescending(x => x.Kcal).Take(10).ToList(),
			Categories = categories,
			ReceiptsCount = receipts.Count,
			ItemsCount = included,
			UnmatchedItemsCount = unmatched
		};
	}

	private async Task<NutritionTotals> LoadTotalsAsync(
		IReadOnlyCollection<Guid> accountIds,
		DateOnly fromDate,
		DateOnly toDate,
		CancellationToken ct)
	{
		var from = fromDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();
		var toExclusive = toDate.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();
		var items = await db.ReceiptItems
			.AsNoTracking()
			.Include(x => x.Product)
			.Where(x => !x.Receipt.IsDeleted
				&& accountIds.Contains(x.Receipt.EmailAccountId)
				&& x.Receipt.PurchaseAt >= from
				&& x.Receipt.PurchaseAt < toExclusive)
			.ToListAsync(ct);

		var result = new NutritionTotals();
		foreach (var item in items.Where(x => x.Product?.Kcal is not null))
		{
			if (!QuantityConverter.TryConvert(item, item.Product!, out var amount))
				continue;
			result = Add(result, item.Product!, amount.Value / 100.0);
		}

		return result;
	}

	private static NutritionTotals Add(
		NutritionTotals total,
		ProductEntity product,
		double factor) =>
		new()
		{
			Kcal = total.Kcal + (product.Kcal ?? 0) * factor,
			Protein = total.Protein + (product.Protein ?? 0) * factor,
			Fat = total.Fat + (product.Fat ?? 0) * factor,
			Carb = total.Carb + (product.Carb ?? 0) * factor
		};

	private static NutritionTargets ReadTargets(UserProfileEntity? profile) =>
		profile is null
			? new NutritionTargets()
			: new NutritionTargets
			{
				Kcal = profile.TargetKcal,
				Protein = profile.TargetProtein,
				Fat = profile.TargetFat,
				Carb = profile.TargetCarb
			};
}
