using Avalonia.Controls;
using Avalonia.Interactivity;
using CalorEase.Desktop.Enums;
using CalorEase.Desktop.Models;
using CalorEase.Desktop.Services;
using Shared;
using System;

namespace CalorEase.Desktop.Views;

public partial class ProductConsumptionDialog : Window
{
	public bool IsSaved { get; private set; }

	private readonly ProductConsumptionSettings _settings;
	private readonly LocalStorageService _storage;
	private readonly ConsumptionService _consumptionService;
	private readonly Guid _productId;

	// Привязки (простая реализация без отдельного VM)
	public string ProductName { get; set; }
	public double Quantity { get; set; }
	public int SelectedModeIndex { get; set; }
	public bool ApplyNow { get; set; }

	public ProductConsumptionDialog(ProductDto productDto, ProductConsumptionSettings settings, LocalStorageService storage, ConsumptionService consumptionService)
	{
		InitializeComponent();
		_settings = settings;
		_storage = storage;
		_consumptionService = consumptionService;
		_productId = productDto.Id;

		ProductName = productDto.DisplayName;
		Quantity = settings.Quantity;
		SelectedModeIndex = (int)settings.Mode;
		ApplyNow = false;

		this.DataContext = this;
	}

	private async void OnSave(object? sender, RoutedEventArgs e)
	{
		_settings.Quantity = Quantity;
		_settings.Mode = (ConsumptionModeType)SelectedModeIndex;
		await _storage.SaveProductConsumptionSettingsAsync(_settings);

		// Если пользователь выбрал моментальный режим и отметил checkbox — применяем сразу (время = сейчас)
		if (ApplyNow && _settings.Mode == ConsumptionModeType.InstantOnPurchase)
		{
			await _consumptionService.ConsumeAsync(_productId, DateTime.Now);
		}

		IsSaved = true;
		Close();
	}

	private void OnCancel(object? sender, RoutedEventArgs e)
	{
		IsSaved = false;
		Close();
	}
}