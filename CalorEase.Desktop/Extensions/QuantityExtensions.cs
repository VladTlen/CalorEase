namespace CalorEase.Desktop.Extensions;

public static class QuantityExtensions
{
	public static string ToDisplayString(this double value, string unit)
	{
		var format = unit is "кг" or "л"
			? "F3"
			: "F0";

		return string.IsNullOrWhiteSpace(unit)
			? value.ToString(format)
			: $"{value.ToString(format)} {unit}";
	}
}
