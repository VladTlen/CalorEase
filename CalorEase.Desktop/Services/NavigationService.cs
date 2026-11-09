using Microsoft.Extensions.DependencyInjection;
using System;

namespace CalorEase.Desktop.Services;

public class NavigationService
{
	private readonly IServiceProvider _serviceProdivder;

	public NavigationService(IServiceProvider serviceProvider)
	{
		_serviceProdivder = serviceProvider;
	}

	public event Action<object>? CurrentPageChanged;

	public void NavigateTo<TViewModel>() where TViewModel : notnull
	{
		var viewModel = _serviceProdivder.GetRequiredService<TViewModel>();
		CurrentPageChanged?.Invoke(viewModel);
	}
}
