using CalorEase.Desktop.Enums;
using CalorEase.Desktop.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CalorEase.Desktop.Services;

public class StandardConsumptionMode : IConsumptionMode
{
	public ConsumptionModeType ModeType => ConsumptionModeType.Standard;

	public Task<IEnumerable<ConsumptionItem>> GenerateConsumptionsAsync(ProductConsumptionSettings settings, DateTime contextDate)
	{
		var item = new ConsumptionItem
		{
			ProductName = string.Empty, // заполняется выше по DTO/ID
			Quantity = settings.Quantity,
			Unit = settings.Unit,
			ConsumedAt = contextDate
		};
		return Task.FromResult<IEnumerable<ConsumptionItem>>(new[] { item });
	}
}
