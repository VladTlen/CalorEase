using Domain.Entities;

namespace Application.Interfaces.Services;

public interface IEmailAccessTokenProvider
{
	Task<string?> GetAccessTokenAsync(EmailAccountEntity account, CancellationToken ct = default);
}
