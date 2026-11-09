using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CalorEase.Desktop.ViewModels;
using CalorEase.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace CalorEase.Desktop;

public partial class App : Application
{
	public static IServiceProvider? ServiceProvider { get; set; }
	public override void Initialize()
	{
		AvaloniaXamlLoader.Load(this);
	}

	public override void OnFrameworkInitializationCompleted()
	{
		if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
		{
			var mainViewModel = ServiceProvider!.GetRequiredService<MainWindowViewModel>();
			desktop.MainWindow = new MainWindow
			{
				DataContext = mainViewModel,
			};
		}

		base.OnFrameworkInitializationCompleted();
	}
}