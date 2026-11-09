using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastucture.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastucture.Repositories;

public class MessageRepository : IMessageRepository
{
	private readonly CalorEaseDbContext _db;
	private readonly ILogger<MessageRepository> _logger;

	public MessageRepository(CalorEaseDbContext db, ILogger<MessageRepository> logger)
	{
		_db = db;
		_logger = logger;
	}

	public async Task<HashSet<string>> FilterNewIdsAsync(IEnumerable<string> messageIds, CancellationToken ct = default)
	{
		try
		{
			var ids = messageIds.ToList();
			if (!ids.Any())
				return new HashSet<string>();

			var existingIds = await _db.Messages
				.Where(m => ids.Contains(m.MessageId))
				.Select(m => m.MessageId)
				.ToListAsync(ct);

			return ids.Except(existingIds).ToHashSet();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Ошибка при фильтрации новых ID сообщений");
			throw;
		}

	}

	public async Task<DateTime?> LastMessageDateAsync(CancellationToken ct = default)
	{
		try
		{
			var lastMessage = await _db.Messages.OrderByDescending(m => m.ReceivedAt).FirstOrDefaultAsync(ct);
			return lastMessage?.ReceivedAt;
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Ошибка при получении даты последнего сообщения");
			throw;
		}
	}
	public async Task SaveMessagesAsync(IEnumerable<MessageEntity> messages, CancellationToken ct = default)
	{
		try
		{
			_db.Messages.AddRange(messages);
			await _db.SaveChangesAsync(ct);
		}
		catch (DbUpdateException ex)
		{
			_logger.LogError(ex, "Ошибка сохранения сообщений в БД");
			throw;
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Неизвестная ошибка при сохранении сообщений");
			throw;
		}
	}

	public async Task<List<ReceiptEntity>> GetReceiptsForRematchAsync(CancellationToken ct = default)
	{
		return await _db.Receipts
			.Where(r => (r.Status == ProcessingStatus.Parsed || r.Status == ProcessingStatus.Failed)
						&& r.Items.Any(i => i.ProductId == null))
			.Include(r => r.Items)
			.ToListAsync(ct);
	}

	public async Task UpdateReceiptsAsync(IEnumerable<ReceiptEntity> receipts, CancellationToken ct = default)
	{
		try
		{
			foreach (var receipt in receipts)
			{
				_db.Receipts.Update(receipt);
			}
			await _db.SaveChangesAsync(ct);
			_logger.LogInformation($"Обновлено {receipts.Count()} чеков");
		}
		catch (DbUpdateException ex)
		{
			_logger.LogError(ex, "Ошибка при обновлении чеков в БД");
			throw;
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Неизвестная ошибка при обновлении чеков");
			throw;
		}
	}
}
