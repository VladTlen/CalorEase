using System.ComponentModel.DataAnnotations;

namespace Infrastucture.Mail;

public sealed record MailMessageDto([Required]string MailMessageId, string? Subject, string? Sender, DateTime ReceivedAt, string? HtmlBody);
