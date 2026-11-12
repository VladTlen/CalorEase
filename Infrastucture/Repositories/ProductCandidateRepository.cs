using Application.Interfaces.Repositories;
using Domain.Entities;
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

	public Task AddRangeAsync(IEnumerable<ProductCandidateEntity> candidates, CancellationToken ct = default)
	{
		db.ProductCandidates.AddRange(candidates);
		return Task.CompletedTask;
	}

	public Task SaveChangesAsync(CancellationToken ct = default) =>
		db.SaveChangesAsync(ct);
}
