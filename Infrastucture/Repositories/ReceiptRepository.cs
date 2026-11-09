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
			.ToListAsync(ct);
	}

	public async Task<List<ReceiptItemEntity>> GetAllItemsAsync(CancellationToken ct)
	{
		return await _db.ReceiptItems
			.Include(i => i.Product)
			.ToListAsync(ct);
	}

	public async Task<List<ReceiptItemEntity>> GetItemsForPeriodAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
	{
		var fromDateTime = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();
		var toExclusive = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();

		return await _db.ReceiptItems
			.AsNoTracking()
			.Include(i => i.Product)
			.Where(i => i.Receipt.PurchaseAt >= fromDateTime && i.Receipt.PurchaseAt < toExclusive)
			.ToListAsync(ct);
	}

	public async Task<List<ReceiptEntity>> GetReceiptsByProductIdAsync(Guid productId, CancellationToken ct = default)
	{
		return await _db.Receipts
			.Where(r => r.PurchaseAt != null && r.Items.Any(i => i.ProductId == productId))
			.Include(r => r.Items)
			.ToListAsync(ct);
	}
}
