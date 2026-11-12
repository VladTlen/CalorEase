using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Services;
using CalorEase.TelegramBot;
using CalorEase.TelegramBot.Services;
using Infrastucture.Data;
using Infrastucture.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Globalization;
using Telegram.Bot;

var token = Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN");
if (string.IsNullOrWhiteSpace(token))
{
	Console.Error.WriteLine("TELEGRAM_BOT_TOKEN не задан. Укажите токен Telegram-бота в переменной окружения.");
	return 1;
}

var connectionString = Environment.GetEnvironmentVariable("POSTGRES_CONNECTION_STRING");
if (string.IsNullOrWhiteSpace(connectionString))
{
	Console.Error.WriteLine("POSTGRES_CONNECTION_STRING не задан. Укажите строку подключения к PostgreSQL.");
	return 1;
}

var allowedChatIds = ParseAllowedChatIds(Environment.GetEnvironmentVariable("TELEGRAM_ALLOWED_CHAT_IDS"));

var services = new ServiceCollection();
services.AddLogging(builder => builder.AddConsole().SetMinimumLevel(LogLevel.Information));

services.AddDbContext<CalorEaseDbContext>(options => options.UseNpgsql(connectionString));
services.AddScoped<IReceiptRepository, ReceiptRepository>();
services.AddScoped<IProductCandidateRepository, ProductCandidateRepository>();
services.AddScoped<INutritionReportService, NutritionReportService>();

services.AddSingleton<ITelegramBotClient>(_ => new TelegramBotClient(token));
services.AddSingleton(new TelegramBotOptions(allowedChatIds));
services.AddSingleton<TelegramBotService>();

using var provider = services.BuildServiceProvider();
using var cts = new CancellationTokenSource();

Console.CancelKeyPress += (_, eventArgs) =>
{
	eventArgs.Cancel = true;
	cts.Cancel();
};

try
{
	await provider.GetRequiredService<TelegramBotService>().RunAsync(cts.Token);
	return 0;
}
catch (OperationCanceledException)
{
	return 0;
}
catch (Exception ex)
{
	Console.Error.WriteLine(
		$"Не удалось запустить Telegram-бота ({ex.GetType().Name}). Проверьте TELEGRAM_BOT_TOKEN и подключение к PostgreSQL.");
	return 1;
}

static IReadOnlySet<long> ParseAllowedChatIds(string? raw)
{
	var ids = new HashSet<long>();
	if (string.IsNullOrWhiteSpace(raw))
		return ids;

	foreach (var part in raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
	{
		if (long.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out var chatId))
		{
			ids.Add(chatId);
		}
		else
		{
			Console.Error.WriteLine("TELEGRAM_ALLOWED_CHAT_IDS: пропущено некорректное значение.");
		}
	}

	return ids;
}
