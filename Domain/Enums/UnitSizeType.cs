using System.ComponentModel;

namespace Domain.Enums;

public enum UnitSizeType
{
	[Description("")]
	None = 0,

	[Description("г")]
	Gram,

	[Description("кг")]
	Kilogram,

	[Description("мл")]
	Milliliter,

	[Description("л")]
	Liter,

	[Description("шт")]
	Piece
}
