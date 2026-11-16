using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastucture.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastucture.Repositories;

public sealed class EmailAccountRepository(CalorEaseDbContext db) : IEmailAccountRepository
{
	public Task<EmailAccountEntity?> GetActiveAsync(CancellationToken ct = default) =>
		db.EmailAccounts
			.Where(x => x.IsActive)
			.OrderBy(x => x.CreatedAt)
			.FirstOrDefaultAsync(ct);

	public Task<List<EmailAccountEntity>> GetActiveAllAsync(CancellationToken ct = default) =>
		db.EmailAccounts
			.Where(x => x.IsActive)
			.OrderBy(x => x.CreatedAt)
			.ToListAsync(ct);

	public async Task UpdateAsync(EmailAccountEntity account, CancellationToken ct = default)
	{
		db.EmailAccounts.Update(account);
		await db.SaveChangesAsync(ct);
	}
}
