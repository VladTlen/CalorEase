using CalorEase.Desktop.Enums;
using CalorEase.Desktop.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CalorEase.Desktop.Services;

public class AutomaticDailyConsumptionMode : IConsumptionMode
{
	public ConsumptionModeType ModeType => ConsumptionModeType.AutomaticDaily;

	public Task<IEnumerable<ConsumptionItem>> GenerateConsumptionsAsync(ProductConsumptionSettings settings, DateTime contextDate)
	{
		// Если режим активен в заданный день — вернуть запись на этот день.
		if (settings.ActiveForAllDays || (settings.DaysOfWeek?.Contains(contextDate.DayOfWeek) == true))
		{
			var item = new ConsumptionItem
			{
				Quantity = settings.Quantity,
				Unit = settings.Unit,
				ConsumedAt = contextDate
			};
			return Task.FromResult<IEnumerable<ConsumptionItem>>(new[] { item });
		}
		return Task.FromResult<IEnumerable<ConsumptionItem>>(Array.Empty<ConsumptionItem>());
	}
}
