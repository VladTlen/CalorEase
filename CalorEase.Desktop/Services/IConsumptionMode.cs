using CalorEase.Desktop.Enums;
using CalorEase.Desktop.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CalorEase.Desktop.Services;

public interface IConsumptionMode
{
	ConsumptionModeType ModeType { get; }

	/// <summary>
	/// Возвращает список записей потребления (может быть пустым).
	/// </summary>
	Task<IEnumerable<ConsumptionItem>> GenerateConsumptionsAsync(ProductConsumptionSettings settings, DateTime contextDate);
}
