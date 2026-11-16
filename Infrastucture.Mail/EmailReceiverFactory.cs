using Application.Interfaces.Services;
using Domain.Entities;
using Mail.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastucture.Mail;

public sealed class EmailReceiverFactory(
	IPasswordProtector passwordProtector,
	IEmailAccessTokenProvider accessTokenProvider,
	EmailConfiguration emailConfiguration,
	ILogger<ImapMessageFetcher> imapLogger,
	ILogger<GmailApiMessageFetcher> gmailLogger) : IEmailReceiverFactory
{
	public async Task<IEmailReceiver> CreateAsync(
		EmailAccountEntity account,
		CancellationToken ct = default)
	{
		var accessToken = await accessTokenProvider.GetAccessTokenAsync(account, ct);

		if (account.Provider == Domain.Enums.EmailProvider.Google &&
			account.AuthType == Domain.Enums.EmailAuthType.OAuth)
		{
			if (string.IsNullOrWhiteSpace(accessToken))
				throw new InvalidOperationException(
					$"Для OAuth-ящика {account.EmailAddress} не получен access token.");

			return new GmailApiMessageFetcher(
				account,
				accessToken,
				emailConfiguration.Senders,
				gmailLogger);
		}

		return new ImapMessageFetcher(
			account,
			passwordProtector,
			emailConfiguration.Senders,
			imapLogger,
			accessToken);
	}
}
