using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class ReceiptProcessingService(
	IEmailReceiverFactory emailReceiverFactory,
	IMessageRepository messageRepository,
	IEmailAccountRepository emailAccountRepository,
	IReceiptParserResolver resolver,
	IProductMatcher matcher,
	ILogger<ReceiptProcessingService> logger) : IProcessingService
{
	public async Task ProcessAsync(EmailAccountEntity account, CancellationToken ct = default)
	{
		logger.LogInformation("🔄 Запуск обработки писем для ящика {EmailAccountId}...", account.Id);

		try
		{
			await using var emailReceiver = await emailReceiverFactory.CreateAsync(account, ct);

			var messages = await emailReceiver.ReadMessagesAsync(account.LastFetchedAt, ct);
			logger.LogInformation($"📬 Получено {messages.Count()} писем с почты");
			if (!messages.Any())
			{
				logger.LogInformation("✅ Новых писем нет, обработка завершена");
				await MarkFetchedAsync(account, ct);
				return;
			}
			var newIds = await messageRepository.FilterNewIdsAsync(
				account.Id, messages.Select(m => m.MessageId), ct);

			var newMessages = messages
				.Where(m => newIds.Contains(m.MessageId))
				.ToList();

			if (!newMessages.Any())
			{
				logger.LogInformation("✅ Все письма уже обработаны ранее");
				await MarkFetchedAsync(account, ct);
				return;
			}

			int processed = 0;
			int failed = 0;

			logger.LogInformation($"🆕 Обнаружено {newMessages.Count} новых писем для обработки");
			foreach (var message in newMessages)
			{
				message.EmailAccountId = account.Id;
				try
				{
					await ProcessMessageAsync(message, account, ct);
					processed++;
				}
				catch (Exception ex)
				{
					failed++;
					logger.LogError(ex, $"❌ Ошибка при обработке письма {message.MessageId} от {message.Sender}");
				}
			}

			await messageRepository.SaveMessagesAsync(newMessages, ct);
			await MarkFetchedAsync(account, ct);
		}
		catch (Exception ex)
		{
			logger.LogCritical(ex, "💥 Критическая ошибка при обработке писем");
			throw;
		}
	}

	private async Task MarkFetchedAsync(EmailAccountEntity account, CancellationToken ct)
	{
		account.LastFetchedAt = DateTime.UtcNow;
		await emailAccountRepository.UpdateAsync(account, ct);
	}

	/// <summary>
	/// Повторно выполняет матчинг для чеков, у которых есть товары без ProductId.
	/// </summary>
	public async Task RematchAsync(CancellationToken ct = default)
	{
		logger.LogInformation("🔄 Запуск повторного матчинга...");

		try
		{
			var receiptsToRematch = await messageRepository.GetReceiptsForRematchAsync(ct);
			if (!receiptsToRematch.Any())
			{
				logger.LogInformation("✅ Нет чеков, требующих повторного матчинга");
				return;
			}

			int processed = 0;
			int updated = 0;

			foreach (var receipt in receiptsToRematch)
			{
				try
				{
					await EnrichReceiptAsync(receipt, ct);

					var allMatched = receipt.Items.All(i => i.ProductId.HasValue);
					if (allMatched)
					{
						receipt.Status = ProcessingStatus.Matched;
						updated++;
					}

					processed++;
				}
				catch (Exception ex)
				{
					logger.LogError(ex, $"❌ Ошибка при повторном матчинге чека {receipt.Id}");
				}
			}

			await messageRepository.UpdateReceiptsAsync(receiptsToRematch, ct);
			logger.LogInformation($"✅ Повторный матчинг завершён: обработано {processed} чеков, обновлено {updated}");
		}
		catch(Exception ex)
		{
			logger.LogCritical(ex, "💥 Критическая ошибка при повторном матчинге");
			throw;
		}
	}

	/// <summary>
	/// Обрабатывает одно письмо: парсит и обогащает чек
	/// </summary>
	private async Task ProcessMessageAsync(MessageEntity message, EmailAccountEntity account, CancellationToken ct)
	{
		logger.LogDebug($"📩 Начало обработки письма {message.MessageId} от {message.Sender}");
		if (!IsMessageValid(message))
		{
			logger.LogWarning($"⚠️ Письмо {message.MessageId} пропущено: отсутствует отправитель или HTML-тело");
			return;
		}

		var parser = resolver.Resolve(message.Sender!);
		if (parser is null)
		{
			logger.LogWarning($"⚠️ Письмо {message.MessageId} пропущено: парсер не найден для отправителя {message.Sender}");
			return;
		}

		var receipt = parser.Parse(message.HtmlBody!, ct);
		if (receipt is null)
		{
			logger.LogWarning($"⚠️ Письмо {message.MessageId} пропущено: не удалось распарсить чек");
			return;
		}

		if (receipt.Status == ProcessingStatus.Failed)
		{
			logger.LogWarning($"⚠️ Ошибка парсинга письма {message.MessageId}: {receipt.ErrorMessage}");
			return;
		}

		logger.LogInformation($"📄 Чек из письма {message.MessageId} содержит {receipt.Items.Count} товаров");

		receipt.EmailAccountId = account.Id;
		await EnrichReceiptAsync(receipt, ct);

		var matchedCount = receipt.Items.Count(i => i.ProductId.HasValue);

		logger.LogInformation($"🔗 Для чека из письма {message.MessageId} найдено {matchedCount} продуктов из {receipt.Items.Count}");

		message.Receipts.Add(receipt);

		logger.LogDebug("✅ Письмо {MessageId} успешно обработано", message.MessageId);
	}

	/// <summary>
	/// Проверяет валидность письма для обработки
	/// </summary>
	private static bool IsMessageValid(MessageEntity message) =>
		message.Sender is not null &&
		message.HtmlBody is not null;

	/// <summary>
	/// Обогащает чек: подставляет ProductId и дату истечения
	/// </summary>
	private async Task EnrichReceiptAsync(ReceiptEntity receipt, CancellationToken ct)
	{
		foreach (var item in receipt.Items)
		{			
			await EnrichReceiptItemAsync(item, receipt.PurchaseAt, ct);
		}
	}

	/// <summary>
	/// Обогащает один элемент чека
	/// </summary>
	private async Task EnrichReceiptItemAsync(
		ReceiptItemEntity item,
		DateTime? purchaseDate,
		CancellationToken ct)
	{
		var matchResult = await matcher.MatchAsync(item.RawName, ct);

		if (!matchResult.IsMatched)
		{
			item.Status = ProcessingStatus.Failed;
			logger.LogWarning($"🔍 Не найден продукт для товара '{item.RawName}' (сходство: {matchResult.Score}%)");
			return;
		}

		item.ProductId = matchResult.ProductId;
		item.Status = ProcessingStatus.Matched;
		logger.LogDebug($"✅ Товар '{item.RawName}' сопоставлен с продуктом ID {matchResult.ProductId} (сходство: {matchResult.Score}%)");

		// Если есть срок годности и дата покупки, вычисляем дату истечения
		if (purchaseDate.HasValue && matchResult.ShelfLifeDays.HasValue)
		{
			item.ExpirationDate = purchaseDate.Value.AddDays(matchResult.ShelfLifeDays.Value);
			logger.LogDebug($"📅 Для товара '{item.RawName}' рассчитана дата истечения: {item.ExpirationDate}");
		}
	}
}
