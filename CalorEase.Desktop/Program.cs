using Avalonia;
using CalorEase.Desktop.Data;
using CalorEase.Desktop.Services;
using CalorEase.Desktop.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;

namespace CalorEase.Desktop;

internal sealed class Program
{
	[STAThread]
	public static void Main(string[] args) => BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);


	public static AppBuilder BuildAvaloniaApp()
	{
		var services = new ServiceCollection();

		services.AddHttpClient<ApiClient>(client =>
		{
			client.BaseAddress = new Uri("https://localhost:7205");
		});

		var dbPath = Path.Combine(AppContext.BaseDirectory, "calorease.db");
		services.AddDbContext<LocalDbContext>(options =>
		{
			options.UseSqlite($"Data Source={dbPath}");
		});

		services.AddSingleton<IConsumptionMode, StandardConsumptionMode>();
		services.AddSingleton<IConsumptionMode, AutomaticDailyConsumptionMode>();
		services.AddSingleton<IConsumptionMode, InstantOnPurchaseConsumptionMode>();
		services.AddSingleton<ConsumptionModeFactory>();
		services.AddSingleton<ConsumptionService>();

		services.AddSingleton<SelectedDateService>();
		services.AddSingleton<NavigationService>();
		services.AddScoped<LocalStorageService>();

		services.AddTransient<MainWindowViewModel>();
		services.AddTransient<ProductsViewModel>();
		services.AddTransient<DiaryViewModel>();
		services.AddTransient<ReportViewModel>();

		App.ServiceProvider = services.BuildServiceProvider();

		return AppBuilder.Configure<App>()
			.UsePlatformDetect()
#if DEBUG
			.WithDeveloperTools()
#endif
			.WithInterFont()
			.LogToTrace();
	}
}
