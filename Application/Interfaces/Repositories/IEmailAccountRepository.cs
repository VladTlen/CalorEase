using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IEmailAccountRepository
{
	Task<EmailAccountEntity?> GetActiveAsync(CancellationToken ct = default);
	Task<List<EmailAccountEntity>> GetActiveAllAsync(CancellationToken ct = default);
	Task UpdateAsync(EmailAccountEntity account, CancellationToken ct = default);
}
