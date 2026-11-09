using CalorEase.Desktop.Enums;
using CalorEase.Desktop.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CalorEase.Desktop.Services;

public class InstantOnPurchaseConsumptionMode : IConsumptionMode
{
	public ConsumptionModeType ModeType => ConsumptionModeType.InstantOnPurchase;

	public Task<IEnumerable<ConsumptionItem>> GenerateConsumptionsAsync(ProductConsumptionSettings settings, DateTime contextDate)
	{
		// Этот режим не генерирует запись по дате планирования;
		// должен вызываться в момент фиксации покупки с текущей датой/временем.
		var item = new ConsumptionItem
		{
			Quantity = settings.Quantity,
			Unit = settings.Unit,
			ConsumedAt = contextDate
		};
		return Task.FromResult<IEnumerable<ConsumptionItem>>(new[] { item });
	}
}
