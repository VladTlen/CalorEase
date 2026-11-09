using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;

namespace Application.Services;

public class NutritionReportService(IReceiptRepository receiptRepository) : INutritionReportService
{
	private const string SourceLabel = "чеки покупок (куплено, не съедено)";

	public async Task<MonthlyNutritionDto> GetMonthlyNutritionAsync(
		DateOnly from,
		DateOnly to,
		CancellationToken ct = default)
	{
		var items = await receiptRepository.GetItemsForPeriodAsync(from, to, ct);
		var days = Math.Max(0, to.DayNumber - from.DayNumber + 1);

		// TODO: пересчёт единиц дублирует DiaryViewModel и содержит известный баг для штучных
		// продуктов. Унифицировать через QuantityConverter отдельной задачей с golden-тестами.
		// TODO: покупки ≠ потребление (курица на неделю). Для перехода на съеденное нужен
		// серверный Consumption + синк из Desktop — отдельная задача, не MVP.
		var totals = items
			.Where(i => i.Product is not null && i.Quantity.HasValue)
			.GroupBy(_ => 1)
			.Select(g => new
			{
				Kcal = g.Sum(i => (i.Product!.Kcal ?? 0) * (i.Quantity!.Value / 100.0)),
				Protein = g.Sum(i => (i.Product!.Protein ?? 0) * (i.Quantity!.Value / 100.0)),
				Fat = g.Sum(i => (i.Product!.Fat ?? 0) * (i.Quantity!.Value / 100.0)),
				Carb = g.Sum(i => (i.Product!.Carb ?? 0) * (i.Quantity!.Value / 100.0)),
				ItemsCount = g.Count()
			})
			.FirstOrDefault();

		return new MonthlyNutritionDto
		{
			From = from,
			To = to,
			Days = days,
			SourceLabel = SourceLabel,
			Kcal = totals?.Kcal ?? 0,
			Protein = totals?.Protein ?? 0,
			Fat = totals?.Fat ?? 0,
			Carb = totals?.Carb ?? 0,
			ItemsCount = totals?.ItemsCount ?? 0
		};
	}
}
