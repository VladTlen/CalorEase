using Application.Interfaces.Services;
using Domain.Entities;
using Mail.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastucture.Mail;

public sealed class EmailReceiverFactory(
	IPasswordProtector passwordProtector,
	IEmailAccessTokenProvider accessTokenProvider,
	EmailConfiguration emailConfiguration,
	ILogger<ImapMessageFetcher> logger) : IEmailReceiverFactory
{
	public async Task<IEmailReceiver> CreateAsync(
		EmailAccountEntity account,
		CancellationToken ct = default)
	{
		var accessToken = await accessTokenProvider.GetAccessTokenAsync(account, ct);
		return new ImapMessageFetcher(
			account,
			passwordProtector,
			emailConfiguration.Senders,
			logger,
			accessToken);
	}
}
