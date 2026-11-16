using Application.Interfaces.Services;
using Domain.Entities;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit.Security;
using Microsoft.Extensions.Logging;

namespace Infrastucture.Mail;

public class ImapMessageFetcher : IEmailReceiver, IAsyncDisposable
{
	private readonly ImapClient _client = new ImapClient();
	private readonly EmailAccountEntity _account;
	private readonly string _password;
	private readonly string? _oauthAccessToken;
	private readonly IReadOnlyList<string> _senders;
	private readonly ILogger<ImapMessageFetcher> _logger;
	private bool _disposed;

	public ImapMessageFetcher(
		EmailAccountEntity account,
		IPasswordProtector passwordProtector,
		IReadOnlyList<string> senders,
		ILogger<ImapMessageFetcher> logger,
		string? oauthAccessToken = null)
	{
		_account = account ?? throw new ArgumentNullException(nameof(account));
		_password = string.IsNullOrWhiteSpace(account.EncryptedPassword)
			? ""
			: passwordProtector.Unprotect(account.EncryptedPassword);
		_oauthAccessToken = oauthAccessToken;
		_senders = senders ?? throw new ArgumentNullException(nameof(senders));
		_logger = logger ?? throw new ArgumentNullException(nameof(logger));
	}

	public async Task<IEnumerable<MessageEntity>> ReadMessagesAsync(DateTime? after, CancellationToken ct = default)
	{
		if (after is null)
		{
			after = DateTime.UtcNow.AddMonths(-1);
			_logger.LogInformation(
				"Дата последнего обработанного письма не найдена. Будет выполнен поиск писем за последний месяц, начиная с {Date}.",
				after.Value);
		}
		else
		{
			_logger.LogInformation("Дата последнего обработанного письма: {Date}", after.Value);
		}

		var sendersList = _senders.ToList();
		if (sendersList.Count == 0)
		{
			var errorMessage = "Список отправителей пуст! Проверьте конфигурацию в appsettings.json";
			_logger.LogError(errorMessage);
			throw new ArgumentException(errorMessage, nameof(sendersList));
		}

		if (_disposed)
			throw new ObjectDisposedException(nameof(ImapMessageFetcher));

		_logger.LogInformation("📥 Подключение к почтовому серверу...");

		try
		{
			await ConnectAsync(ct);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "❌ Ошибка подключения к почтовому серверу");
			throw;
		}

		var inbox = _client.Inbox;
		if (!inbox.IsOpen)
		{
			_logger.LogDebug("📂 Открытие папки 'Входящие'...");
			await inbox.OpenAsync(FolderAccess.ReadOnly, ct);
		}

		SearchQuery? query = null;

		foreach (var sender in sendersList)
		{
			var part = SearchQuery.FromContains(sender);
			query = query == null ? part : query.Or(part);
		}

		if (after != null)
		{
			var dateQuery = SearchQuery.DeliveredAfter(after.Value);
			query = query != null ? query.And(dateQuery) : dateQuery;
		}

		_logger.LogDebug("Выполняется поиск писем...");
		var uids = await inbox.SearchAsync(query!, ct);
		_logger.LogDebug("Найдено {Count} писем по критериям", uids.Count);

		var messages = new List<MessageEntity>();
		int skippedNoBody = 0;

		foreach (var uid in uids)
		{
			try
			{
				var message = await inbox.GetMessageAsync(uid, ct);
				if (string.IsNullOrEmpty(message.HtmlBody))
				{
					skippedNoBody++;
					_logger.LogWarning("Письмо {Uid} пропущено: отсутствует HTML-тело", uid);
					continue;
				}
				messages.Add(new MessageEntity
				{
					EmailAccountId = _account.Id,
					MessageId = message.MessageId!,
					Subject = message.Subject,
					Sender = message.From.Mailboxes.FirstOrDefault()?.Address,
					ReceivedAt = message.Date.DateTime.ToUniversalTime(),//БЫЛО просто DateTime
					HtmlBody = message.HtmlBody
				});
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "Ошибка при загрузке письма {Uid}, пропускаем", uid);
			}
		}
		if (skippedNoBody > 0)
		{
			_logger.LogWarning("Пропущено {Skipped} писем без HTML-тела", skippedNoBody);
		}

		return messages;
	}

	private async Task ConnectAsync(CancellationToken ct = default)
	{
		if (_client.IsConnected && _client.IsAuthenticated)
			return;

		_logger.LogDebug("Подключение к IMAP-серверу...");
		await _client.ConnectAsync(_account.ImapHost, 993, true, ct);
		_logger.LogDebug("Аутентификация...");
		if (!string.IsNullOrWhiteSpace(_oauthAccessToken))
		{
			await _client.AuthenticateAsync(
				new SaslMechanismOAuth2(_account.EmailAddress, _oauthAccessToken),
				ct);
		}
		else
		{
			await _client.AuthenticateAsync(_account.EmailAddress, _password, ct);
		}
		_logger.LogDebug("Подключение и аутентификация выполнены");

	}
	public async ValueTask DisposeAsync()
	{
		if (_disposed)
			return;

		_disposed = true;

		if (_client.IsConnected)
		{
			try
			{
				await _client.DisconnectAsync(true);
				_logger.LogDebug("Отключено от IMAP-сервера");
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "Ошибка при отключении от IMAP-сервера");
			}
		}

		_client.Dispose();
	}
}
