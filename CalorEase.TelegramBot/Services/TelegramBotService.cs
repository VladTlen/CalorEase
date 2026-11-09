using Application.DTOs;
using Application.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace CalorEase.TelegramBot.Services;

public sealed class TelegramBotService(
	ITelegramBotClient botClient,
	IServiceScopeFactory scopeFactory,
	TelegramBotOptions options,
	ILogger<TelegramBotService> logger)
{
	private const string StartText =
		"Привет! Я показываю КБЖУ по чекам покупок — это куплено, а не съедено.\n" +
		"Нажми /help, чтобы посмотреть доступные команды.";

	private const string HelpText =
		"/month — КБЖУ за последние 30 дней (по чекам покупок)";

	private const string NoDataText =
		"За последние 30 дней данных нет.\n" +
		"Проверьте, что чеки загружены.";

	public async Task RunAsync(CancellationToken ct)
	{
		if (options.AllowedChatIds.Count == 0)
		{
			logger.LogWarning(
				"TELEGRAM_ALLOWED_CHAT_IDS пуст: бот запущен, но не будет отвечать ни на одну команду.");
		}

		var me = await botClient.GetMe(ct);
		logger.LogInformation("Telegram-бот @{Username} запущен (long polling).", me.Username);

		botClient.StartReceiving(
			updateHandler: HandleUpdateAsync,
			errorHandler: HandleErrorAsync,
			cancellationToken: ct);

		try
		{
			await Task.Delay(Timeout.InfiniteTimeSpan, ct);
		}
		catch (OperationCanceledException) when (ct.IsCancellationRequested)
		{
			// Штатная остановка по Ctrl+C.
		}
	}

	private async Task HandleUpdateAsync(ITelegramBotClient bot, Update update, CancellationToken ct)
	{
		var message = update.Message;
		if (message?.Text is null || string.IsNullOrWhiteSpace(message.Text))
			return;

		var chatId = message.Chat.Id;
		if (!options.AllowedChatIds.Contains(chatId))
		{
			logger.LogInformation("Сообщение из чата {ChatId} проигнорировано: чат не в allowlist.", chatId);
			return;
		}

		var command = ParseCommand(message.Text);
		if (command is null)
			return;

		try
		{
			await DispatchCommandAsync(bot, chatId, command, ct);
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "Ошибка обработки команды {Command} в чате {ChatId}.", command, chatId);
			await TrySendMessageAsync(bot, chatId, "Внутренняя ошибка, попробуйте позже", ct);
		}
	}

	private Task DispatchCommandAsync(
		ITelegramBotClient bot,
		long chatId,
		string command,
		CancellationToken ct) =>
		command switch
		{
			"/start" => bot.SendMessage(chatId, StartText, cancellationToken: ct),
			"/help" => bot.SendMessage(chatId, HelpText, cancellationToken: ct),
			"/month" => HandleMonthAsync(bot, chatId, ct),
			_ => bot.SendMessage(chatId, "не понял. /help", cancellationToken: ct)
		};

	private async Task HandleMonthAsync(ITelegramBotClient bot, long chatId, CancellationToken ct)
	{
		var today = DateOnly.FromDateTime(DateTime.Now);
		var from = today.AddDays(-29);

		using var scope = scopeFactory.CreateScope();
		var reportService = scope.ServiceProvider.GetRequiredService<INutritionReportService>();
		var summary = await reportService.GetMonthlyNutritionAsync(from, today, ct);

		var text = summary.ItemsCount == 0
			? NoDataText
			: FormatMonthly(summary);

		await bot.SendMessage(chatId, text, cancellationToken: ct);
	}

	private async Task TrySendMessageAsync(
		ITelegramBotClient bot,
		long chatId,
		string text,
		CancellationToken ct)
	{
		try
		{
			await bot.SendMessage(chatId, text, cancellationToken: ct);
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "Не удалось отправить сообщение об ошибке в чат {ChatId}.", chatId);
		}
	}

	private Task HandleErrorAsync(ITelegramBotClient bot, Exception ex, CancellationToken ct)
	{
		logger.LogError(ex, "Ошибка long polling Telegram.");
		return Task.CompletedTask;
	}

	private static string? ParseCommand(string text)
	{
		var trimmed = text.Trim();
		if (trimmed.Length == 0)
			return null;

		var command = trimmed.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries)[0];
		var mentionIndex = command.IndexOf('@');
		if (mentionIndex >= 0)
			command = command[..mentionIndex];

		return command.ToLowerInvariant();
	}

	private static string FormatMonthly(MonthlyNutritionDto summary)
	{
		var averageKcal = summary.Days > 0 ? summary.Kcal / summary.Days : 0;
		var averageProtein = summary.Days > 0 ? summary.Protein / summary.Days : 0;
		var averageFat = summary.Days > 0 ? summary.Fat / summary.Days : 0;
		var averageCarb = summary.Days > 0 ? summary.Carb / summary.Days : 0;

		return string.Join('\n', new[]
		{
			$"КБЖУ за последние 30 дней ({summary.From:yyyy-MM-dd} … {summary.To:yyyy-MM-dd})",
			$"Источник: {summary.SourceLabel}",
			$"Калории: {summary.Kcal,6:F0} ккал  (в среднем {averageKcal:F0}/день)",
			$"Белки:   {summary.Protein,6:F0} г     ({averageProtein:F0}/день)",
			$"Жиры:    {summary.Fat,6:F0} г     ({averageFat:F0}/день)",
			$"Углеводы:{summary.Carb,6:F0} г     ({averageCarb:F0}/день)",
			$"Записей: {summary.ItemsCount}"
		});
	}
}
