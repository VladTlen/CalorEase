using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastucture.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastucture.Repositories;

public sealed class ProductCandidateRepository(CalorEaseDbContext db) : IProductCandidateRepository
{
	public Task<List<ProductCandidateEntity>> GetAllAsync(CancellationToken ct = default) =>
		db.ProductCandidates
			.OrderByDescending(x => x.Occurrences)
			.ThenBy(x => x.RawName)
			.ToListAsync(ct);

	public Task<List<ProductCandidateEntity>> GetFilledAsync(int limit, CancellationToken ct = default) =>
		db.ProductCandidates
			.AsNoTracking()
			.Include(x => x.Product)
			.Where(x => x.Status == ProductCandidateStatus.Filled)
			.OrderByDescending(x => x.FilledAt ?? x.UpdatedAt)
			.Take(Math.Clamp(limit, 1, 50))
			.ToListAsync(ct);

	public Task AddRangeAsync(IEnumerable<ProductCandidateEntity> candidates, CancellationToken ct = default)
	{
		db.ProductCandidates.AddRange(candidates);
		return Task.CompletedTask;
	}

	public Task SaveChangesAsync(CancellationToken ct = default) =>
		db.SaveChangesAsync(ct);
}
