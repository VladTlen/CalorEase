using CalorEase.Desktop.Models;
using CalorEase.Desktop.Services;
using CalorEase.Desktop.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shared;
using Shared.Extensions;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace CalorEase.Desktop.ViewModels;

public partial class ProductsViewModel : ObservableObject
{
	private readonly ApiClient _api;
	private readonly LocalStorageService _storage;
	private readonly SelectedDateService _selectedDateService;
	private readonly ConsumptionService _consumptionService;

	[ObservableProperty]
	private ObservableCollection<ProductStorageItem> _items = new();

	[ObservableProperty]
	private string _searchText = string.Empty;

	[ObservableProperty]
	private bool _showAllProducts = false;


	[ObservableProperty]
	private DateTime _selectedDate = DateTime.Today;

	[ObservableProperty]
	private ProductDto? _selectedProductForAdd;

	[ObservableProperty]
	private double _quantityToAdd = 100;

	[ObservableProperty]
	private bool _useKilograms = false;

	public ProductsViewModel(ApiClient api, LocalStorageService storage, SelectedDateService selectedDateService, ConsumptionService consumptionService)
	{
		_api = api;
		_storage = storage;
		_selectedDateService = selectedDateService;
		_consumptionService = consumptionService;
		_selectedDateService.SelectedDateChanged += date => SelectedDate = date;
		LoadData();
	}

	partial void OnSearchTextChanged(string value) => ApplyFilters();
	partial void OnShowAllProductsChanged(bool value) => LoadData();

	private async void LoadData()
	{
		if (ShowAllProducts)
		{
			// Загружаем все продукты из справочника (без количества)
			var products = await _api.GetProductsAsync();
			Items.Clear();
			foreach (var p in products)
			{
				Items.Add(new ProductStorageItem
				{
					ProductId = p.Id,
					DisplayName = p.DisplayName,
					Unit = p.DefaultUnit?.GetDescription() ?? "г",
					Kcal = p.Kcal,
					Protein = p.Protein,
					Fat = p.Fat,
					Carb = p.Carb
				});
			}
		}
		else
		{
			// Загружаем продукты с количеством из чеков
			var quantities = await _api.GetProductQuantitiesAsync();
			var products = await _api.GetProductsAsync();
			var productDict = products.ToDictionary(p => p.Id);

			Items.Clear();
			foreach (var q in quantities)
			{
				if (!productDict.TryGetValue(q.ProductId, out var product)) continue;
				Items.Add(new ProductStorageItem
				{
					ProductId = q.ProductId,
					DisplayName = q.DisplayName,
					TotalQuantity = q.TotalQuantity,
					Unit = q.DefaultUnit,
					Kcal = product.Kcal,
					Protein = product.Protein,
					Fat = product.Fat,
					Carb = product.Carb,
					// NearestExpiration – можно добавить отдельным запросом, пока null
				});
			}
		}
		if (Items.Count > 0)
		{
			try
			{
				var tasks = Items.Select(i => _storage.GetTotalConsumedAsync(i.ProductId)).ToArray();
				var results = await Task.WhenAll(tasks);
				for (int idx = 0; idx < Items.Count; idx++)
				{
					Items[idx].UsedQuantity = results[idx];
				}
			}
			catch
			{
				// не фатально: оставляем UsedQuantity = 0 при ошибке
			}
		}

		ApplyFilters();
	}

	private void ApplyFilters()
	{
		if (string.IsNullOrWhiteSpace(SearchText))
		{
			// Сортируем: сначала непросроченные (с учётом IsExpired), затем просроченные
			var sorted = Items
				.OrderBy(x => x.IsExpired) // false (не просрочен) → true (просрочен) → в конце
				.ToList();
			Items.Clear();
			foreach (var item in sorted)
				Items.Add(item);
		}
		else
		{
			var filtered = Items
				.Where(x => x.DisplayName.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
				.OrderBy(x => x.IsExpired)
				.ToList();
			Items.Clear();
			foreach (var item in filtered)
				Items.Add(item);
		}
	}

	[RelayCommand]
	private async Task AddConsumption()
	{
		if (SelectedProductForAdd == null || QuantityToAdd <= 0) return;

		// При добавлении через «Добавить» используем ConsumptionService, контекст — SelectedDate
		// Перед созданием временно сохраняем пользовательскую порцию в настройках (локально), чтобы режим Standard использовал её
		// Получаем текущие настройки, изменяем Quantity, сохраняем — предполагается, что _storage умеет работать с настройками
		var settings = await _storage.GetProductConsumptionSettingsAsync(SelectedProductForAdd.Id) ?? new ProductConsumptionSettings { ProductId = SelectedProductForAdd.Id };
		settings.Quantity = QuantityToAdd;
		await _storage.SaveProductConsumptionSettingsAsync(settings);

		await _consumptionService.ConsumeAsync(SelectedProductForAdd.Id, SelectedDate);

		LoadData();
	}

	[RelayCommand]
	private void Refresh() => LoadData();


	[RelayCommand]
	private async Task ConsumeAsync(ProductDto product)
	{
		if (product == null) return;

		// Используем ConsumptionService (контекст — SelectedDate)
		await _consumptionService.ConsumeAsync(product.Id, SelectedDate);
	}

	// Переименовано для совпадения с привязками в XAML (EditProductCommand)
	[RelayCommand]
	private async Task EditProduct(ProductStorageItem item)
	{
		if (item == null) return;

		// Получаем полные данные продукта (использует ApiClient.GetProductAsync)
		var dto = await _api.GetProductAsync(item.ProductId);
		if (dto == null) return;

		// Открыть диалог редактирования, передать dto
		var dlg = new ProductEditDialog(dto);
		// Попытаться получить главное окно приложения как владельца диалога
		var lifetime = Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime;
		var owner = lifetime?.MainWindow;
		if (owner != null)
		{
			await dlg.ShowDialog(owner);
		}
		else
		{
			// Фолбек: показать немодально, чтобы не вызывать ArgumentNullException
			dlg.Show();
		}
		if (dlg.IsSaved)
		{
			var update = new Shared.UpdateProductDto
			{
				Kcal = dlg.Kcal,
				Protein = dlg.Protein,
				Fat = dlg.Fat,
				Carb = dlg.Carb,
				ShelfLifeDays = dlg.ShelfLifeDays,
				DefaultUnit = dlg.DefaultUnit,
				UnitSize = dlg.UnitSize
			};
			await _api.UpdateProductAsync(item.ProductId, update);
			LoadData(); // обновляем список
		}
	}

	[RelayCommand]
	private async Task EditConsumption(ProductStorageItem item)
	{
		if (item == null) return;

		var dto = await _api.GetProductAsync(item.ProductId);
		if (dto == null) return;

		// Получаем текущие настройки (можно null -> создаём дефолт)
		var settings = await _storage.GetProductConsumptionSettingsAsync(dto.Id)
					   ?? new ProductConsumptionSettings { ProductId = dto.Id, Quantity = QuantityToAdd };

		// Открываем диалог редактирования настроек
		var dlg = new ProductConsumptionDialog(dto, settings, _storage, _consumptionService);
		var lifetime = Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime;
		var owner = lifetime?.MainWindow;
		if (owner != null)
			await dlg.ShowDialog(owner);
		else
			dlg.Show();

		if (dlg.IsSaved)
			LoadData();
	}
}
