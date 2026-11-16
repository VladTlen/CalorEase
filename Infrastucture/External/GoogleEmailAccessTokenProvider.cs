using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Infrastucture.External;

public sealed class GoogleEmailAccessTokenProvider(
	HttpClient httpClient,
	IPasswordProtector passwordProtector,
	ILogger<GoogleEmailAccessTokenProvider> logger) : IEmailAccessTokenProvider
{
	public async Task<string?> GetAccessTokenAsync(
		EmailAccountEntity account,
		CancellationToken ct = default)
	{
		if (account.AuthType != EmailAuthType.OAuth)
			return null;

		if (string.IsNullOrWhiteSpace(account.EncryptedRefreshToken))
			throw new InvalidOperationException(
				$"Для ящика {account.EmailAddress} нет OAuth refresh token.");

		var refreshToken = passwordProtector.Unprotect(account.EncryptedRefreshToken);
		var clientId = Environment.GetEnvironmentVariable("GOOGLE_CLIENT_ID")
			?? throw new InvalidOperationException("GOOGLE_CLIENT_ID не задан.");
		var clientSecret = Environment.GetEnvironmentVariable("GOOGLE_CLIENT_SECRET")
			?? throw new InvalidOperationException("GOOGLE_CLIENT_SECRET не задан.");

		using var request = new HttpRequestMessage(
			HttpMethod.Post,
			"https://oauth2.googleapis.com/token")
		{
			Content = new FormUrlEncodedContent(new Dictionary<string, string>
			{
				["client_id"] = clientId,
				["client_secret"] = clientSecret,
				["refresh_token"] = refreshToken,
				["grant_type"] = "refresh_token"
			})
		};

		using var response = await httpClient.SendAsync(request, ct);
		var body = await response.Content.ReadAsStringAsync(ct);
		if (!response.IsSuccessStatusCode)
		{
			logger.LogError(
				"Не удалось обновить Google OAuth token для {Email}: {Status} {Body}",
				account.EmailAddress,
				(int)response.StatusCode,
				body);
			throw new InvalidOperationException(
				$"Google refresh token error {(int)response.StatusCode}: {body}");
		}

		using var document = JsonDocument.Parse(body);
		return document.RootElement.GetProperty("access_token").GetString();
	}
}
