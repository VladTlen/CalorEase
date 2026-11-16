using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastucture.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastucture.Repositories;

public class ReceiptRepository : IReceiptRepository
{
	private readonly CalorEaseDbContext _db;
	public ReceiptRepository(CalorEaseDbContext db)
	{
		_db = db;
	}

	public async Task<List<ReceiptEntity>> ReceiptsAsync(CancellationToken ct = default)
	{
		return await _db.Receipts
			.Include(r => r.Items)
                .ThenInclude(i => i.Product)
            .Where(r => !r.IsDeleted)
            .ToListAsync(ct);
	}

	public Task<List<ReceiptEntity>> GetReceiptsForDateAsync(DateOnly date, CancellationToken ct = default) =>
		GetReceiptsForPeriodAsync(date, date, ct);

	public async Task<List<ReceiptEntity>> GetReceiptsForPeriodAsync(
		DateOnly from,
		DateOnly to,
		CancellationToken ct = default)
	{
		var fromDateTime = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();
		var toExclusive = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();

		return await _db.Receipts
			.AsNoTracking()
			.Include(r => r.Items)
				.ThenInclude(i => i.Product)
			.Where(r => !r.IsDeleted && r.PurchaseAt >= fromDateTime && r.PurchaseAt < toExclusive)
			.OrderBy(r => r.PurchaseAt)
			.ToListAsync(ct);
	}

	public async Task<List<ReceiptItemEntity>> GetAllItemsAsync(CancellationToken ct)
	{
		return await _db.ReceiptItems
			.Include(i => i.Product)
			.ToListAsync(ct);
	}

	public async Task<List<ReceiptItemEntity>> GetUnmatchedItemsAsync(CancellationToken ct = default)
	{
		return await _db.ReceiptItems
			.AsNoTracking()
			.Where(i => i.ProductId == null && !i.Receipt.IsDeleted)
			.ToListAsync(ct);
	}

	public async Task<List<ReceiptItemEntity>> GetUnmatchedItemsForUpdateAsync(CancellationToken ct = default)
	{
		return await _db.ReceiptItems
			.Where(i => i.ProductId == null && !i.Receipt.IsDeleted)
			.ToListAsync(ct);
	}

	public async Task<List<ReceiptItemEntity>> GetItemsForPeriodAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
	{
		var fromDateTime = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();
		var toExclusive = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();

		return await _db.ReceiptItems
			.AsNoTracking()
			.Include(i => i.Product)
			.Where(i => !i.Receipt.IsDeleted && i.Receipt.PurchaseAt >= fromDateTime && i.Receipt.PurchaseAt < toExclusive)
			.ToListAsync(ct);
	}

	public async Task<List<ReceiptEntity>> GetReceiptsByProductIdAsync(Guid productId, CancellationToken ct = default)
	{
		return await _db.Receipts
			.Where(r => !r.IsDeleted && r.PurchaseAt != null && r.Items.Any(i => i.ProductId == productId))
			.Include(r => r.Items)
			.ToListAsync(ct);
	}
}
