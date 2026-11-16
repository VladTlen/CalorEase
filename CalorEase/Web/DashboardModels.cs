namespace CalorEase.Web;

public sealed class DashboardData
{
	public string UserName { get; init; } = "";
	public DateOnly MonthStart { get; init; }
	public int DaysInMonth { get; init; }
	public int ElapsedDays { get; init; }
	public bool IsCurrentMonth { get; init; }
	public NutritionTotals Totals { get; init; } = new();
	public NutritionTotals PreviousTotals { get; init; } = new();
	public NutritionTargets Targets { get; init; } = new();
	public IReadOnlyList<DailyPoint> Daily { get; init; } = [];
	public IReadOnlyList<TopProduct> TopProducts { get; init; } = [];
	public IReadOnlyList<CategoryPoint> Categories { get; init; } = [];
	public int ReceiptsCount { get; init; }
	public int ItemsCount { get; init; }
	public int UnmatchedItemsCount { get; init; }
}

public sealed class NutritionTotals
{
	public double Kcal { get; init; }
	public double Protein { get; init; }
	public double Fat { get; init; }
	public double Carb { get; init; }
}

public sealed class NutritionTargets
{
	public double Kcal { get; init; } = 2000;
	public double Protein { get; init; } = 100;
	public double Fat { get; init; } = 70;
	public double Carb { get; init; } = 250;
}

public sealed class DailyPoint
{
	public DateOnly Date { get; init; }
	public double Kcal { get; init; }
	/// <summary>Сумма цен позиций чеков за день, в рублях.</summary>
	public double Amount { get; init; }
}

public sealed class TopProduct
{
	public string Name { get; init; } = "";
	public double Kcal { get; init; }
	public double Protein { get; init; }
	public double Fat { get; init; }
	public double Carb { get; init; }
	public string Category { get; init; } = "Прочее";
}

public sealed class CategoryPoint
{
	public string Name { get; init; } = "";
	public double Kcal { get; init; }
	public double Share { get; init; }
}
