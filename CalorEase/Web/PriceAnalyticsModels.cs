namespace CalorEase.Web;

public enum PriceDimension
{
	Mass,
	Volume,
	Piece
}

public sealed class PriceObservation
{
	public Guid ProductId { get; init; }
	public string ProductName { get; init; } = "";
	public PriceDimension Dimension { get; init; }
	public double QuantityBase { get; init; }
	public double UnitPrice { get; init; }
	public double Total { get; init; }
	public DateTime PurchaseAt { get; init; }
	public string StoreName { get; init; } = "";
}

public sealed class PriceMovement
{
	public Guid ProductId { get; init; }
	public string ProductName { get; init; } = "";
	public string DimensionLabel { get; init; } = "";
	public double FirstPrice { get; init; }
	public double LastPrice { get; init; }
	public double MinPrice { get; init; }
	public double MaxPrice { get; init; }
	public double ChangeAbs { get; init; }
	public double ChangePercent { get; init; }
	public DateTime FirstDate { get; init; }
	public DateTime LastDate { get; init; }
	public int Observations { get; init; }
}

public sealed class StorePriceComparison
{
	public string ProductName { get; init; } = "";
	public string DimensionLabel { get; init; } = "";
	public string CheapStore { get; init; } = "";
	public string ExpensiveStore { get; init; } = "";
	public double MinPrice { get; init; }
	public double MaxPrice { get; init; }
	public double DifferencePercent { get; init; }
}

public sealed class BasketComparison
{
	public DateOnly CurrentFrom { get; init; }
	public DateOnly CurrentTo { get; init; }
	public DateOnly PreviousFrom { get; init; }
	public DateOnly PreviousTo { get; init; }
	/// <summary>
	/// Медианное изменение цены за единицу по сопоставимым товарам.
	/// Не зависит от того, купили ли товара больше или меньше.
	/// </summary>
	public double ChangePercent { get; init; }
	public int ComparableProducts { get; init; }
	public int CurrentProducts { get; init; }
	public double CoveragePercent => CurrentProducts == 0 ? 0 : ComparableProducts * 100.0 / CurrentProducts;
}

public sealed class ProductPriceOption
{
	public Guid ProductId { get; init; }
	public string ProductName { get; init; } = "";
	public PriceDimension Dimension { get; init; }
	public string DimensionLabel { get; init; } = "";
}

public sealed class ProductPriceHistory
{
	public Guid ProductId { get; init; }
	public string ProductName { get; init; } = "";
	public string DimensionLabel { get; init; } = "";
	public IReadOnlyList<PriceObservation> Observations { get; init; } = [];
	public double LastPrice { get; init; }
	public double MinPrice { get; init; }
	public double MaxPrice { get; init; }
	public double AveragePrice { get; init; }
	public double ChangePercent { get; init; }
}

public sealed class PriceAnalyticsData
{
	public DateOnly From { get; init; }
	public DateOnly To { get; init; }
	public int ProductsWithHistory { get; init; }
	public int ObservationsCount { get; init; }
	public IReadOnlyList<ProductPriceOption> ProductOptions { get; init; } = [];
	public IReadOnlyList<PriceMovement> Risers { get; init; } = [];
	public IReadOnlyList<PriceMovement> Fallers { get; init; } = [];
	public IReadOnlyList<PriceMovement> LargestSpread { get; init; } = [];
	public IReadOnlyList<StorePriceComparison> StoreComparisons { get; init; } = [];
	public BasketComparison? Basket { get; init; }
}
