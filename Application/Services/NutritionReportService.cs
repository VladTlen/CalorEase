using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services;

public class NutritionReportService(IReceiptRepository receiptRepository) : INutritionReportService
{
	private const string SourceLabel = "куплено (считаем, что всё съедено)";

	public Task<MonthlyNutritionDto> GetMonthlyNutritionAsync(
		DateOnly from,
		DateOnly to,
		CancellationToken ct = default) =>
		GetNutritionAsync(from, to, ct);

	public async Task<MonthlyNutritionDto> GetNutritionAsync(
		DateOnly from,
		DateOnly to,
		CancellationToken ct = default)
	{
		var items = await receiptRepository.GetItemsForPeriodAsync(from, to, ct);
		var days = Math.Max(1, to.DayNumber - from.DayNumber + 1);

		var included = new List<(ReceiptItemEntity Item, double Amount)>();
		var contributions = new Dictionary<Guid, Contribution>();
		var unmatched = 0;
		var noKbju = 0;

		foreach (var item in items)
		{
			if (item.Product is null)
			{
				unmatched++;
				continue;
			}

			if (item.Product.Kcal is null)
			{
				noKbju++;
				continue;
			}

			if (!QuantityConverter.TryConvert(item, item.Product, out var amount))
				continue;

			// КБЖУ продуктов задаётся на 100 г / 100 мл.
			var factor = amount.Value / 100.0;
			included.Add((item, factor));

			if (!contributions.TryGetValue(item.Product.Id, out var contribution))
			{
				contribution = new Contribution { Name = item.Product.DisplayName };
				contributions[item.Product.Id] = contribution;
			}

			contribution.Protein += (item.Product.Protein ?? 0) * factor;
			contribution.Fat += (item.Product.Fat ?? 0) * factor;
			contribution.Carb += (item.Product.Carb ?? 0) * factor;
		}

		return new MonthlyNutritionDto
		{
			From = from,
			To = to,
			Days = days,
			SourceLabel = SourceLabel,
			Kcal = included.Sum(x => (x.Item.Product!.Kcal ?? 0) * x.Amount),
			Protein = included.Sum(x => (x.Item.Product!.Protein ?? 0) * x.Amount),
			Fat = included.Sum(x => (x.Item.Product!.Fat ?? 0) * x.Amount),
			Carb = included.Sum(x => (x.Item.Product!.Carb ?? 0) * x.Amount),
			ItemsCount = included.Count,
			ReceiptsCount = items.Select(x => x.ReceiptEntityId).Distinct().Count(),
			TotalItemsCount = items.Count,
			UnmatchedItemsCount = unmatched,
			NoKbjuItemsCount = noKbju,
			TopProtein = Top(contributions.Values, x => x.Protein),
			TopFat = Top(contributions.Values, x => x.Fat),
			TopCarb = Top(contributions.Values, x => x.Carb)
		};
	}

	private static List<NutritionContributionDto> Top(
		IEnumerable<Contribution> contributions,
		Func<Contribution, double> selector) =>
		contributions
			.Where(x => selector(x) > 0)
			.OrderByDescending(selector)
			.ThenBy(x => x.Name)
			.Take(3)
			.Select(x => new NutritionContributionDto
			{
				ProductName = x.Name,
				Amount = selector(x)
			})
			.ToList();

	private sealed class Contribution
	{
		public string Name { get; init; } = "";
		public double Protein { get; set; }
		public double Fat { get; set; }
		public double Carb { get; set; }
	}
}
