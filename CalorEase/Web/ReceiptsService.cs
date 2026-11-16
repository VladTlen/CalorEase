using Application.Services;
using Infrastucture.Data;
using Microsoft.EntityFrameworkCore;

namespace CalorEase.Web;

public sealed class ReceiptsService(
	CalorEaseDbContext db,
	CurrentUserService currentUser)
{
	public async Task<List<ReceiptCard>> LoadAsync(
		DateOnly fromDate,
		DateOnly toDate,
		bool includeDeleted,
		CancellationToken ct = default)
	{
		var user = await currentUser.GetUserAsync(ct);
		if (user?.GroupId is null)
			return [];

		var accountIds = await db.EmailAccounts
			.Where(x => x.GroupId == user.GroupId)
			.Select(x => x.Id)
			.ToListAsync(ct);

		var from = fromDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();
		var toExclusive = toDate.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).ToUniversalTime();

		var receipts = await db.Receipts
			.AsNoTracking()
			.Include(x => x.Items)
			.ThenInclude(x => x.Product)
			.Where(x => accountIds.Contains(x.EmailAccountId)
				&& x.PurchaseAt >= from
				&& x.PurchaseAt < toExclusive
				&& (includeDeleted || !x.IsDeleted))
			.OrderByDescending(x => x.PurchaseAt)
			.ToListAsync(ct);

		return receipts.Select(ToCard).ToList();
	}

	public async Task<bool> SoftDeleteAsync(Guid receiptId, CancellationToken ct = default)
	{
		var receipt = await GetOwnedReceiptAsync(receiptId, ct);
		if (receipt is null)
			return false;

		receipt.IsDeleted = true;
		receipt.DeletedAt = DateTime.UtcNow;
		await db.SaveChangesAsync(ct);
		return true;
	}

	public async Task<bool> RestoreAsync(Guid receiptId, CancellationToken ct = default)
	{
		var receipt = await GetOwnedReceiptAsync(receiptId, ct);
		if (receipt is null)
			return false;

		receipt.IsDeleted = false;
		receipt.DeletedAt = null;
		await db.SaveChangesAsync(ct);
		return true;
	}

	public async Task<bool> UpdateItemAsync(
		Guid itemId,
		string rawName,
		double? quantity,
		long? price,
		long? sum,
		CancellationToken ct = default)
	{
		var user = await currentUser.GetUserAsync(ct);
		if (user?.GroupId is null)
			return false;

		var item = await db.ReceiptItems
			.Include(x => x.Receipt)
			.FirstOrDefaultAsync(x => x.Id == itemId, ct);
		if (item is null)
			return false;

		var ownsReceipt = await db.EmailAccounts.AnyAsync(
			x => x.Id == item.Receipt.EmailAccountId && x.GroupId == user.GroupId,
			ct);
		if (!ownsReceipt)
			return false;

		item.RawName = rawName.Trim();
		item.Quantity = quantity;
		item.Price = price;
		item.Sum = sum;
		await db.SaveChangesAsync(ct);
		return true;
	}

	private async Task<Domain.Entities.ReceiptEntity?> GetOwnedReceiptAsync(
		Guid receiptId,
		CancellationToken ct)
	{
		var user = await currentUser.GetUserAsync(ct);
		if (user?.GroupId is null)
			return null;

		var receipt = await db.Receipts.FirstOrDefaultAsync(x => x.Id == receiptId, ct);
		if (receipt is null)
			return null;

		var ownsReceipt = await db.EmailAccounts.AnyAsync(
			x => x.Id == receipt.EmailAccountId && x.GroupId == user.GroupId,
			ct);
		return ownsReceipt ? receipt : null;
	}

	private static ReceiptCard ToCard(Domain.Entities.ReceiptEntity receipt)
	{
		var lines = new List<ReceiptLine>();
		double kcal = 0, protein = 0, fat = 0, carb = 0;

		foreach (var item in receipt.Items)
		{
			var product = item.Product;
			var category = product?.Category is { Length: > 0 } c
				? c
				: ProductCategoryClassifier.Classify(item.RawName);

			var lineKcal = 0d;
			var lineProtein = 0d;
			var lineFat = 0d;
			var lineCarb = 0d;

			if (product is not null &&
				product.Kcal is not null &&
				QuantityConverter.TryConvert(item, product, out var amount))
			{
				var factor = amount.Value / 100.0;
				lineKcal = product.Kcal.Value * factor;
				lineProtein = (product.Protein ?? 0) * factor;
				lineFat = (product.Fat ?? 0) * factor;
				lineCarb = (product.Carb ?? 0) * factor;
			}

			kcal += lineKcal;
			protein += lineProtein;
			fat += lineFat;
			carb += lineCarb;

			lines.Add(new ReceiptLine
			{
				Id = item.Id,
				RawName = item.RawName,
				ProductName = product?.DisplayName ?? "Не сопоставлено",
				Quantity = item.Quantity,
				QuantityUnit = item.QuantityUnit,
				Price = item.Price,
				Sum = item.Sum,
				Kcal = lineKcal,
				Protein = lineProtein,
				Fat = lineFat,
				Carb = lineCarb,
				Category = category
			});
		}

		return new ReceiptCard
		{
			Id = receipt.Id,
			PurchaseAt = receipt.PurchaseAt?.ToLocalTime() ?? receipt.CreatedAt.ToLocalTime(),
			StoreName = receipt.StoreName ?? "Магазин не определён",
			IsDeleted = receipt.IsDeleted,
			TotalKcal = kcal,
			TotalProtein = protein,
			TotalFat = fat,
			TotalCarb = carb,
			TotalSum = lines.Sum(x => x.Sum ?? 0),
			Items = lines
		};
	}
}
