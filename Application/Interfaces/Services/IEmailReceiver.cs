using Domain.Entities;

namespace Application.Interfaces.Services;

public interface IEmailReceiver
{
	Task<IEnumerable<MessageEntity>> ReadMessagesAsync(DateTime? after, CancellationToken ct = default);
}
