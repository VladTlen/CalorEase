using CalorEase.Desktop.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CalorEase.Desktop.ViewModels;

internal partial class MainWindowViewModel : ObservableObject
{
	private readonly NavigationService _navigation;

	[ObservableProperty]
	private object? _currentPage;

	public MainWindowViewModel(NavigationService navigation)
	{
		_navigation = navigation;
		_navigation.CurrentPageChanged += (page) => CurrentPage = page;
		NavigateToProducts();
	}

	[RelayCommand]
	private void NavigateToProducts() => _navigation.NavigateTo<ProductsViewModel>();

	[RelayCommand]
	private void NavigateToDiary() => _navigation.NavigateTo<DiaryViewModel>();

	[RelayCommand]
	private void NavigateToReport() => _navigation.NavigateTo<ReportViewModel>();
}
