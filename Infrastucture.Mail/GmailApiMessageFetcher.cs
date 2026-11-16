using Application.Interfaces.Services;
using Domain.Entities;
using MailKit;
using MimeKit;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Infrastucture.Mail;

/// <summary>
/// Read-only Gmail API receiver. Uses gmail.readonly; does not request
/// gmail.send, gmail.modify, gmail.compose or any write scope.
/// </summary>
public sealed class GmailApiMessageFetcher : IEmailReceiver
{
	private readonly EmailAccountEntity _account;
	private readonly string _accessToken;
	private readonly IReadOnlyList<string> _senders;
	private readonly ILogger<GmailApiMessageFetcher> _logger;
	private readonly HttpClient _httpClient = new();

	public GmailApiMessageFetcher(
		EmailAccountEntity account,
		string accessToken,
		IReadOnlyList<string> senders,
		ILogger<GmailApiMessageFetcher> logger)
	{
		_account = account ?? throw new ArgumentNullException(nameof(account));
		_accessToken = string.IsNullOrWhiteSpace(accessToken)
			? throw new ArgumentException("Gmail access token пуст.", nameof(accessToken))
			: accessToken;
		_senders = senders ?? throw new ArgumentNullException(nameof(senders));
		_logger = logger ?? throw new ArgumentNullException(nameof(logger));
	}

	public async Task<IEnumerable<MessageEntity>> ReadMessagesAsync(
		DateTime? after,
		CancellationToken ct = default)
	{
		if (_senders.Count == 0)
			throw new ArgumentException("Список отправителей пуст.", nameof(_senders));

		after ??= DateTime.UtcNow.AddMonths(-1);
		var query = BuildQuery(after.Value);
		var ids = await ListMessageIdsAsync(query, ct);
		var messages = new List<MessageEntity>();

		foreach (var id in ids)
		{
			try
			{
				var message = await GetMessageAsync(id, ct);
				if (message is not null)
					messages.Add(message);
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, "Gmail API: не удалось загрузить сообщение {Id}", id);
			}
		}

		return messages;
	}

	private string BuildQuery(DateTime after)
	{
		var senders = _senders
			.Where(x => !string.IsNullOrWhiteSpace(x))
			.Select(x => $"from:{x}")
			.ToList();

		var senderQuery = senders.Count == 1
			? senders[0]
			: $"from:({string.Join(" OR ", senders.Select(x => x["from:".Length..]))})";

		return $"{senderQuery} in:inbox after:{after:yyyy/MM/dd}";
	}

	private async Task<List<string>> ListMessageIdsAsync(string query, CancellationToken ct)
	{
		var result = new List<string>();
		string? pageToken = null;

		do
		{
			var url = "https://gmail.googleapis.com/gmail/v1/users/me/messages" +
				$"?q={Uri.EscapeDataString(query)}&maxResults=100";
			if (!string.IsNullOrWhiteSpace(pageToken))
				url += $"&pageToken={Uri.EscapeDataString(pageToken)}";

			using var request = new HttpRequestMessage(HttpMethod.Get, url);
			request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
			using var response = await _httpClient.SendAsync(request, ct);
			var body = await response.Content.ReadAsStringAsync(ct);
			if (!response.IsSuccessStatusCode)
				throw new InvalidOperationException($"Gmail list error {(int)response.StatusCode}: {body}");

			using var document = JsonDocument.Parse(body);
			var root = document.RootElement;
			if (root.TryGetProperty("messages", out var messages))
			{
				foreach (var message in messages.EnumerateArray())
				{
					if (message.TryGetProperty("id", out var id) && id.GetString() is { } value)
						result.Add(value);
				}
			}

			pageToken = root.TryGetProperty("nextPageToken", out var next)
				? next.GetString()
				: null;
		}
		while (!string.IsNullOrWhiteSpace(pageToken));

		return result;
	}

	private async Task<MessageEntity?> GetMessageAsync(string id, CancellationToken ct)
	{
		var url = $"https://gmail.googleapis.com/gmail/v1/users/me/messages/{Uri.EscapeDataString(id)}?format=raw";
		using var request = new HttpRequestMessage(HttpMethod.Get, url);
		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
		using var response = await _httpClient.SendAsync(request, ct);
		var body = await response.Content.ReadAsStringAsync(ct);
		if (!response.IsSuccessStatusCode)
			throw new InvalidOperationException($"Gmail get error {(int)response.StatusCode}: {body}");

		using var document = JsonDocument.Parse(body);
		if (!document.RootElement.TryGetProperty("raw", out var rawElement) ||
			rawElement.GetString() is not { } raw)
			return null;

		var bytes = DecodeBase64Url(raw);
		using var stream = new MemoryStream(bytes);
		var mime = await MimeMessage.LoadAsync(stream, ct);
		if (string.IsNullOrWhiteSpace(mime.HtmlBody))
			return null;

		return new MessageEntity
		{
			EmailAccountId = _account.Id,
			MessageId = string.IsNullOrWhiteSpace(mime.MessageId) ? $"gmail-{id}" : mime.MessageId,
			Subject = mime.Subject,
			Sender = mime.From.Mailboxes.FirstOrDefault()?.Address,
			ReceivedAt = mime.Date.UtcDateTime == default ? DateTime.UtcNow : mime.Date.UtcDateTime,
			HtmlBody = mime.HtmlBody
		};
	}

	private static byte[] DecodeBase64Url(string value)
	{
		var base64 = value.Replace('-', '+').Replace('_', '/');
		switch (base64.Length % 4)
		{
			case 2: base64 += "=="; break;
			case 3: base64 += "="; break;
		}
		return Convert.FromBase64String(base64);
	}

	public ValueTask DisposeAsync()
	{
		_httpClient.Dispose();
		return ValueTask.CompletedTask;
	}
}
