using Application.DTOs;

namespace Application.Interfaces.Services;

public interface INutritionReportService
{
	Task<MonthlyNutritionDto> GetMonthlyNutritionAsync(
		DateOnly from,
		DateOnly to,
		CancellationToken ct = default);

	Task<MonthlyNutritionDto> GetNutritionAsync(
		DateOnly from,
		DateOnly to,
		CancellationToken ct = default);
}
