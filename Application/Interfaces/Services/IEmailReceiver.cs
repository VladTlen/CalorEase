using Domain.Entities;

namespace Application.Interfaces.Services;

public interface IEmailReceiver : IAsyncDisposable
{
	Task<IEnumerable<MessageEntity>> ReadMessagesAsync(DateTime? after, CancellationToken ct = default);
}
