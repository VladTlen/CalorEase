using CalorEase.Desktop.Models;
using CalorEase.Desktop.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shared;
using Shared.Extensions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace CalorEase.Desktop.ViewModels;

public partial class DiaryViewModel : ObservableObject
{
	private readonly LocalStorageService _storage;
	private readonly ApiClient _apiClient;

	[ObservableProperty]
	private DateTimeOffset? _selectedDate = DateTimeOffset.Now;

	[ObservableProperty]
	private ObservableCollection<ConsumptionItem> _items = new();

	[ObservableProperty]
	private double _totalKcal;
	[ObservableProperty]
	private double _totalProtein;
	[ObservableProperty]
	private double _totalFat;
	[ObservableProperty]
	private double _totalCarb;

	[ObservableProperty]
	private List<ProductDto> _availableProducts = new();

	[ObservableProperty]
	private ProductDto? _selectedProduct;

	[ObservableProperty]
	private double _quantityToAdd = 100;

	public DiaryViewModel(LocalStorageService storage, ApiClient apiClient)
	{
		_storage = storage;
		_apiClient = apiClient;
		LoadProducts();
		LoadData();
	}

	partial void OnSelectedDateChanged(DateTimeOffset? value)
	{
		if (value.HasValue)
			LoadData();
		else
		{
			Items.Clear();
			TotalKcal = 0;
			TotalProtein = 0;
			TotalFat = 0;
			TotalCarb = 0;
		}
	}
	private async void LoadProducts()
	{
		var list = await _apiClient.GetProductsAsync();
		AvailableProducts = list;
		SelectedProduct = list.FirstOrDefault();
	}
	private async void LoadData()
	{
		if (!SelectedDate.HasValue)
		{
			Items.Clear();
			TotalKcal = 0;
			TotalProtein = 0;
			TotalFat = 0;
			TotalCarb = 0;
			return;
		}

		var records = await _storage.GetConsumptionsForDateAsync(SelectedDate.Value.Date);
		var products = await _apiClient.GetProductsAsync();
		var dict = products.ToDictionary(p => p.Id);

		Items.Clear();

		double kcal = 0, protein = 0, fat = 0, carb = 0;

		foreach (var rec in records)
		{
			if (!dict.TryGetValue(rec.ProductId, out var product))
				continue;

			double factor = rec.Quantity / 100.0;
			var item = new ConsumptionItem
			{
				ProductName = product.DisplayName,
				Quantity = rec.Quantity,
				Unit = product.DefaultUnit?.GetDescription() ?? "г",
				Kcal = (product.Kcal ?? 0) * factor,
				Protein = (product.Protein ?? 0) * factor,
				Fat = (product.Fat ?? 0) * factor,
				Carb = (product.Carb ?? 0) * factor,
				ConsumedAt = rec.ConsumedAt
			};

			kcal += item.Kcal;
			protein += item.Protein;
			fat += item.Fat;
			carb += item.Carb;

			Items.Add(item);
		}

		TotalKcal = kcal;
		TotalProtein = protein;
		TotalFat = fat;
		TotalCarb = carb;
	}

	[RelayCommand]
	private async Task AddConsumption()
	{
		if (SelectedProduct == null || QuantityToAdd <= 0) return;
		var consumedAt = SelectedDate?.DateTime ?? DateTime.Now;
		await _storage.AddConsumptionAsync(SelectedProduct.Id, QuantityToAdd, consumedAt);
		LoadData();
	}
}