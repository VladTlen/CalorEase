using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public enum QuantityDimension
{
	None,
	Gram,
	Milliliter,
	Piece
}

public readonly record struct QuantityAmount(double Value, QuantityDimension Dimension);

public static class QuantityConverter
{
	/// <summary>
	/// Переводит количество из ReceiptItem в базовую единицу продукта:
	/// граммы, миллилитры или штуки. Для штучных товаров используется
	/// UnitSize продукта (вес/объём одной единицы или упаковки).
	/// </summary>
	public static bool TryConvert(
		ReceiptItemEntity item,
		ProductEntity product,
		out QuantityAmount amount)
	{
		amount = default;
		if (item.Quantity is null or <= 0)
			return false;

		var quantity = item.Quantity.Value;
		var unit = NormalizeUnit(item.QuantityUnit);

		switch (unit)
		{
			case "кг":
				amount = new QuantityAmount(quantity * 1000, QuantityDimension.Gram);
				return true;
			case "г":
				amount = new QuantityAmount(quantity, QuantityDimension.Gram);
				return true;
			case "л":
				amount = new QuantityAmount(quantity * 1000, QuantityDimension.Milliliter);
				return true;
			case "мл":
				amount = new QuantityAmount(quantity, QuantityDimension.Milliliter);
				return true;
			case "шт":
			case "":
				return TryConvertPieces(quantity, product, out amount);
			default:
				return false;
		}
	}

	private static bool TryConvertPieces(
		double quantity,
		ProductEntity product,
		out QuantityAmount amount)
	{
		amount = default;

		if (product.UnitSize is > 0)
		{
			var dimension = product.DefaultUnit is UnitSizeType.Milliliter or UnitSizeType.Liter
				? QuantityDimension.Milliliter
				: QuantityDimension.Gram;

			amount = new QuantityAmount(quantity * product.UnitSize.Value, dimension);
			return true;
		}

		if (product.DefaultUnit == UnitSizeType.Piece)
		{
			amount = new QuantityAmount(quantity, QuantityDimension.Piece);
			return true;
		}

		return false;
	}

	private static string NormalizeUnit(string? unit) =>
		(string.IsNullOrWhiteSpace(unit) ? "" : unit.Trim().ToLowerInvariant())
		.TrimEnd('.');
}
