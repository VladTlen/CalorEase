using Avalonia.Controls;
using Avalonia.Interactivity;
using Domain.Enums;
using Shared;
using System;
using System.Collections;
using System.Linq;

namespace CalorEase.Desktop.Views;

public partial class ProductEditDialog : Window
{
	public bool IsSaved { get; private set; }
	public double? Kcal { get; private set; }
	public double? Protein { get; private set; }
	public double? Fat { get; private set; }
	public double? Carb { get; private set; }
	public int? ShelfLifeDays { get; private set; }
	public UnitSizeType? DefaultUnit { get; private set; }
	public double? UnitSize { get; private set; }

	public ProductEditDialog(ProductDto dto)
	{
		InitializeComponent();

		// Заполнение полей
		KcalBox.Text = dto.Kcal?.ToString() ?? string.Empty;
		ProteinBox.Text = dto.Protein?.ToString() ?? string.Empty;
		FatBox.Text = dto.Fat?.ToString() ?? string.Empty;
		CarbBox.Text = dto.Carb?.ToString() ?? string.Empty;
		ShelfBox.Text = dto.ShelfLifeDays?.ToString() ?? string.Empty;
		UnitSizeBox.Text = dto.UnitSize?.ToString() ?? string.Empty;

		// Заполнить ComboBox значениями enum
		if (UnitBox.Items is IList list)
		{
			list.Clear();
			foreach (UnitSizeType v in Enum.GetValues(typeof(UnitSizeType)))
				list.Add(v);
		}
		SaveButton.Click += SaveButton_Click;
		CancelButton.Click += (_, _) => Close();
	}

	private void SaveButton_Click(object? sender, RoutedEventArgs e)
	{
		double.TryParse(KcalBox.Text, out var kcalVal);
		double.TryParse(ProteinBox.Text, out var proteinVal);
		double.TryParse(FatBox.Text, out var fatVal);
		double.TryParse(CarbBox.Text, out var carbVal);
		int.TryParse(ShelfBox.Text, out var shelfVal);
		double.TryParse(UnitSizeBox.Text, out var unitSizeVal);

		Kcal = string.IsNullOrWhiteSpace(KcalBox.Text) ? null : (double?)kcalVal;
		Protein = string.IsNullOrWhiteSpace(ProteinBox.Text) ? null : (double?)proteinVal;
		Fat = string.IsNullOrWhiteSpace(FatBox.Text) ? null : (double?)fatVal;
		Carb = string.IsNullOrWhiteSpace(CarbBox.Text) ? null : (double?)carbVal;
		ShelfLifeDays = string.IsNullOrWhiteSpace(ShelfBox.Text) ? null : (int?)shelfVal;
		UnitSize = string.IsNullOrWhiteSpace(UnitSizeBox.Text) ? null : (double?)unitSizeVal;
		DefaultUnit = UnitBox.SelectedItem is UnitSizeType u ? u : (UnitSizeType?)null;

		IsSaved = true;
		Close();
	}
}