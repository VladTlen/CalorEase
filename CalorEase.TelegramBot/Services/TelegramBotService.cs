using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Text;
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
		"/month — КБЖУ за последние 30 дней (по чекам покупок)\n" +
		"/date YYYY-MM-DD — все чеки за дату (без даты — сегодня)\n" +
		"/receipts — все чеки за последний месяц (от сегодняшней даты)\n" +
		"/receipts_calendar [YYYY-MM] — все чеки за календарный месяц\n" +
		"/unmatched — очередь несматченных продуктов\n" +
		"/filled [N] — последние заполненные продукты (по умолчанию 10)";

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

		var command = ParseCommand(message.Text, out var argument);
		if (command is null)
			return;

		try
		{
			await DispatchCommandAsync(bot, chatId, command, argument, ct);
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
		string? argument,
		CancellationToken ct) =>
		command switch
		{
			"/start" => bot.SendMessage(chatId, StartText, cancellationToken: ct),
			"/help" => bot.SendMessage(chatId, HelpText, cancellationToken: ct),
			"/month" => HandleMonthAsync(bot, chatId, ct),
			"/date" => HandleDateAsync(bot, chatId, argument, ct),
			"/receipts" => HandleReceiptsAsync(bot, chatId, ct),
			"/receipts_calendar" => HandleCalendarReceiptsAsync(bot, chatId, argument, ct),
			"/unmatched" => HandleUnmatchedAsync(bot, chatId, ct),
			"/filled" => HandleFilledAsync(bot, chatId, argument, ct),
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

	private async Task HandleDateAsync(
		ITelegramBotClient bot,
		long chatId,
		string? argument,
		CancellationToken ct)
	{
		DateOnly date;
		if (string.IsNullOrWhiteSpace(argument))
		{
			date = DateOnly.FromDateTime(DateTime.Now);
		}
		else if (!DateOnly.TryParseExact(
			argument.Trim(),
			"yyyy-MM-dd",
			CultureInfo.InvariantCulture,
			DateTimeStyles.None,
			out date))
		{
			await bot.SendMessage(
				chatId,
				"Укажите дату в формате YYYY-MM-DD, например: /date 2026-11-12",
				cancellationToken: ct);
			return;
		}

		using var scope = scopeFactory.CreateScope();
		var receiptRepository = scope.ServiceProvider.GetRequiredService<IReceiptRepository>();
		var receipts = await receiptRepository.GetReceiptsForDateAsync(date, ct);

		await bot.SendMessage(
			chatId,
			FormatReceipts(date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), receipts),
			cancellationToken: ct);
	}

	private async Task HandleReceiptsAsync(ITelegramBotClient bot, long chatId, CancellationToken ct)
	{
		var today = DateOnly.FromDateTime(DateTime.Now);
		await SendReceiptsAsync(bot, chatId, today.AddMonths(-1), today, ct);
	}

	private async Task HandleCalendarReceiptsAsync(
		ITelegramBotClient bot,
		long chatId,
		string? argument,
		CancellationToken ct)
	{
		var today = DateOnly.FromDateTime(DateTime.Now);
		DateOnly firstDay;

		if (string.IsNullOrWhiteSpace(argument))
		{
			firstDay = new DateOnly(today.Year, today.Month, 1);
		}
		else if (!DateTime.TryParseExact(
			argument.Trim(),
			"yyyy-MM",
			CultureInfo.InvariantCulture,
			DateTimeStyles.None,
			out var parsedMonth))
		{
			await bot.SendMessage(
				chatId,
				"Укажите месяц в формате YYYY-MM, например: /receipts_calendar 2026-11",
				cancellationToken: ct);
			return;
		}
		else
		{
			firstDay = new DateOnly(parsedMonth.Year, parsedMonth.Month, 1);
		}

		var lastDay = firstDay.AddMonths(1).AddDays(-1);
		await SendReceiptsAsync(bot, chatId, firstDay, lastDay, ct);
	}

	private async Task SendReceiptsAsync(
		ITelegramBotClient bot,
		long chatId,
		DateOnly from,
		DateOnly to,
		CancellationToken ct)
	{
		using var scope = scopeFactory.CreateScope();
		var receiptRepository = scope.ServiceProvider.GetRequiredService<IReceiptRepository>();
		var receipts = await receiptRepository.GetReceiptsForPeriodAsync(from, to, ct);

		var period = $"{from:yyyy-MM-dd} … {to:yyyy-MM-dd}";
		await bot.SendMessage(chatId, FormatReceipts(period, receipts), cancellationToken: ct);
	}

	private async Task HandleUnmatchedAsync(ITelegramBotClient bot, long chatId, CancellationToken ct)
	{
		using var scope = scopeFactory.CreateScope();
		var candidateRepository = scope.ServiceProvider.GetRequiredService<IProductCandidateRepository>();
		var candidates = await candidateRepository.GetAllAsync(ct);
		var active = candidates.Where(x => x.Occurrences > 0).ToList();

		await bot.SendMessage(chatId, FormatCandidates(active), cancellationToken: ct);
	}

	private async Task HandleFilledAsync(
		ITelegramBotClient bot,
		long chatId,
		string? argument,
		CancellationToken ct)
	{
		var limit = 10;
		if (int.TryParse(argument, out var parsed))
			limit = Math.Clamp(parsed, 1, 20);

		using var scope = scopeFactory.CreateScope();
		var candidateRepository = scope.ServiceProvider.GetRequiredService<IProductCandidateRepository>();
		var candidates = await candidateRepository.GetFilledAsync(limit, ct);

		await bot.SendMessage(chatId, FormatFilled(candidates), cancellationToken: ct);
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

	private static string? ParseCommand(string text, out string? argument)
	{
		argument = null;
		var trimmed = text.Trim();
		if (trimmed.Length == 0)
			return null;

		var parts = trimmed.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
		var command = parts[0];
		if (parts.Length > 1)
			argument = parts[1].Trim();

		var mentionIndex = command.IndexOf('@');
		if (mentionIndex >= 0)
			command = command[..mentionIndex];

		return command.ToLowerInvariant();
	}

	private static string FormatCandidates(IReadOnlyList<ProductCandidateEntity> candidates)
	{
		if (candidates.Count == 0)
			return "Очередь несматченных продуктов пуста.";

		var pending = candidates.Count(x => x.Status == ProductCandidateStatus.Pending);
		var needsReview = candidates.Count(x => x.Status == ProductCandidateStatus.NeedsReview);
		var failed = candidates.Count(x => x.Status == ProductCandidateStatus.Failed);
		var processing = candidates.Count(x => x.Status == ProductCandidateStatus.Processing);

		var builder = new StringBuilder();
		builder.AppendLine($"Несматченные продукты: {candidates.Count}");
		builder.AppendLine(
			$"В очереди: {pending}, нужна проверка: {needsReview}, ошибки: {failed}, в работе: {processing}");
		builder.AppendLine();

		var shown = 0;
		foreach (var candidate in candidates
			.OrderByDescending(x => x.Occurrences)
			.ThenBy(x => x.RawName))
		{
			if (shown >= 20 || builder.Length > 3500)
				break;

			builder.AppendLine(
				$"{shown + 1}) {candidate.RawName} — {candidate.Occurrences} поз. [{StatusLabel(candidate.Status)}]");
			shown++;
		}

		if (candidates.Count > shown)
			builder.AppendLine($"… и ещё {candidates.Count - shown}");

		return builder.ToString().TrimEnd();
	}

	private static string FormatFilled(IReadOnlyList<ProductCandidateEntity> candidates)
	{
		var filled = candidates.Where(x => x.Product is not null).ToList();
		if (filled.Count == 0)
			return "Заполненных продуктов пока нет.";

		var builder = new StringBuilder();
		builder.AppendLine($"Последние заполненные продукты: {filled.Count}");
		builder.AppendLine();

		var shown = 0;
		foreach (var candidate in filled)
		{
			if (shown >= 10 || builder.Length > 3400)
				break;

			var product = candidate.Product!;
			shown++;
			builder.AppendLine($"{shown}) {candidate.RawName}");
			builder.AppendLine($"   → {product.DisplayName}");
			builder.AppendLine(
				$"   КБЖУ: {FormatNumber(product.Kcal)} / {FormatNumber(product.Protein)} / " +
				$"{FormatNumber(product.Fat)} / {FormatNumber(product.Carb)} на 100 {UnitSuffix(product.DefaultUnit)}");

			if (!string.IsNullOrWhiteSpace(candidate.SourceUrl))
				builder.AppendLine($"   Источник: {candidate.SourceUrl}");
			else
				builder.AppendLine("   Источник: не сохранён (до аудита)");

			var audit = new List<string>();
			if (!string.IsNullOrWhiteSpace(candidate.LookupModel))
				audit.Add($"модель: {candidate.LookupModel}");
			if (candidate.Confidence.HasValue)
				audit.Add($"confidence: {candidate.Confidence.Value:0.00}");

			if (audit.Count > 0)
				builder.AppendLine($"   {string.Join(", ", audit)}");

			builder.AppendLine();
		}

		return builder.ToString().TrimEnd();
	}

	private static string FormatNumber(double? value) =>
		value.HasValue ? value.Value.ToString("0.##", CultureInfo.InvariantCulture) : "—";

	private static string UnitSuffix(Domain.Enums.UnitSizeType unit) =>
		unit switch
		{
			Domain.Enums.UnitSizeType.Gram => "г",
			Domain.Enums.UnitSizeType.Kilogram => "кг",
			Domain.Enums.UnitSizeType.Milliliter => "мл",
			Domain.Enums.UnitSizeType.Liter => "л",
			Domain.Enums.UnitSizeType.Piece => "шт",
			_ => "ед."
		};

	private static string StatusLabel(ProductCandidateStatus status) =>
		status switch
		{
			ProductCandidateStatus.Pending => "в очереди",
			ProductCandidateStatus.Processing => "в работе",
			ProductCandidateStatus.Filled => "заполнен",
			ProductCandidateStatus.Failed => "ошибка",
			ProductCandidateStatus.NeedsReview => "нужна проверка",
			ProductCandidateStatus.Ignored => "непищевой",
			_ => status.ToString()
		};

	private static string FormatReceipts(string period, IReadOnlyList<ReceiptEntity> receipts)
	{
		if (receipts.Count == 0)
			return $"За {period} чеков нет.";

		var builder = new StringBuilder();
		builder.AppendLine($"Чеки за {period}: {receipts.Count}");
		var truncated = false;

		for (var index = 0; index < receipts.Count; index++)
		{
			if (builder.Length > 3500)
			{
				builder.AppendLine("… список обрезан");
				break;
			}

			var receipt = receipts[index];
			var time = receipt.PurchaseAt?.ToLocalTime().ToString("HH:mm", CultureInfo.InvariantCulture) ?? "—";
			var itemsWithSum = receipt.Items.Where(i => i.Sum.HasValue).ToList();
			var total = itemsWithSum.Sum(i => i.Sum!.Value);

			builder.AppendLine();
			builder.AppendLine(
				$"{index + 1}) {time} — {(itemsWithSum.Count > 0 ? FormatMoney(total) : "—")}, позиций: {receipt.Items.Count}");

			foreach (var item in receipt.Items)
			{
				if (builder.Length > 3500)
				{
					builder.AppendLine("… список обрезан");
					truncated = true;
					break;
				}

				var name = item.Product?.DisplayName ?? item.RawName;
				var quantity = item.Quantity.HasValue
					? item.Quantity.Value.ToString("0.###", CultureInfo.InvariantCulture)
					: "—";
				var quantityWithUnit = string.IsNullOrWhiteSpace(item.QuantityUnit)
					? quantity
					: $"{quantity} {item.QuantityUnit}";

				builder.AppendLine($"   • {name} — {quantityWithUnit} — {FormatMoney(item.Sum)}");
			}

			if (truncated)
				break;
		}

		return builder.ToString().TrimEnd();
	}

	private static string FormatMoney(long? kopecks) =>
		kopecks.HasValue
			? (kopecks.Value / 100m).ToString("0.00", CultureInfo.InvariantCulture) + " ₽"
			: "—";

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
