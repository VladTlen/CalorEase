using Application.Interfaces.Services;
using Domain.Entities;
using Mail.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastucture.Mail;

public sealed class EmailReceiverFactory(
	IPasswordProtector passwordProtector,
	EmailConfiguration emailConfiguration,
	ILogger<ImapMessageFetcher> logger) : IEmailReceiverFactory
{
	public IEmailReceiver Create(EmailAccountEntity account) =>
		new ImapMessageFetcher(account, passwordProtector, emailConfiguration.Senders, logger);
}
