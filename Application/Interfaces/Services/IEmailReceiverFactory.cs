using Domain.Entities;

namespace Application.Interfaces.Services;

public interface IEmailReceiverFactory
{
	Task<IEmailReceiver> CreateAsync(EmailAccountEntity account, CancellationToken ct = default);
}
