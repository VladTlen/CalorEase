using CalorEase.Desktop.Models;
using System;
using System.Threading.Tasks;

namespace CalorEase.Desktop.Services;

public class ConsumptionService
{
	private readonly ConsumptionModeFactory _factory;
	private readonly LocalStorageService _storage;
	private readonly ApiClient _api;

	public ConsumptionService(ConsumptionModeFactory factory, LocalStorageService storage, ApiClient api)
	{
		_factory = factory;
		_storage = storage;
		_api = api;
	}

	/// <summary>
	/// Создаёт записи потребления согласно настройкам продукта для заданной даты/контекста.
	/// </summary>
	public async Task ConsumeAsync(Guid productId, DateTime contextDate)
	{
		// Получить настройки продукта (из local storage / api)
		var settings = await _storage.GetProductConsumptionSettingsAsync(productId) ?? new ProductConsumptionSettings { ProductId = productId };
		var mode = _factory.Get(settings.Mode);
		var items = await mode.GenerateConsumptionsAsync(settings, contextDate);

		// Дополнить данные о продукте (имя, ккал и т.д.) при необходимости
		var dto = await _api.GetProductAsync(productId);
		foreach (var ci in items)
		{
			ci.ProductName = dto?.DisplayName ?? string.Empty;
			ci.Kcal = dto?.Kcal ?? 0;
			ci.Protein = dto?.Protein ?? 0;
			ci.Fat = dto?.Fat ?? 0;
			ci.Carb = dto?.Carb ?? 0;
			await _storage.AddConsumptionAsync(productId, ci.Quantity, ci.ConsumedAt);
		}
	}
}
