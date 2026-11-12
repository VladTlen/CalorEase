using Domain.Entities;

namespace Application.Interfaces.Services;

public interface IProcessingService
{
	Task ProcessAsync(EmailAccountEntity account, CancellationToken ct = default);
	Task RematchAsync(CancellationToken ct = default);
}
