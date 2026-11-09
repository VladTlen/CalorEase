using CalorEase.Desktop.Enums;
using System.Collections.Generic;
using System.Linq;

namespace CalorEase.Desktop.Services;

public class ConsumptionModeFactory
{
	private readonly IEnumerable<IConsumptionMode> _modes;

	public ConsumptionModeFactory(IEnumerable<IConsumptionMode> modes)
	{
		_modes = modes;
	}

	public IConsumptionMode Get(ConsumptionModeType type)
	{
		return _modes.First(m => m.ModeType == type);
	}
}
