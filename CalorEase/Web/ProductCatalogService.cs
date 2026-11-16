using Application.Services;
using Domain.Enums;
using Infrastucture.Data;
using Microsoft.EntityFrameworkCore;

namespace CalorEase.Web;

public sealed class ProductCatalogService(
	CalorEaseDbContext db,
	CurrentUserService currentUser)
{
	public async Task<List<ProductListItem>> GetListAsync(
		string? search,
		string? category,
		bool onlyWithPurchases,
		CancellationToken ct = default)
	{
		var products = await db.Products
			.AsNoTracking()
			.Where(x => x.IsActive)
			.ToListAsync(ct);

		var purchases = await LoadPurchaseSummaryAsync(ct);
		var result = new List<ProductListItem>();

		foreach (var product in products)
		{
			var autoCategory = string.IsNullOrWhiteSpace(product.Category);
			var effectiveCategory = autoCategory
				? ProductCategoryClassifier.Classify(product.DisplayName)
				: product.Category!;

			if (!string.IsNullOrWhiteSpace(search)
				&& !product.DisplayName.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase)
				&& !effectiveCategory.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase))
				continue;

			if (!string.IsNullOrWhiteSpace(category) && effectiveCategory != category)
				continue;

			var summary = purchases.GetValueOrDefault(product.Id) ?? PurchaseSummary.Empty;
			if (onlyWithPurchases && summary.Count == 0)
				continue;

			result.Add(new ProductListItem
			{
				Id = product.Id,
				Name = product.DisplayName,
				Category = effectiveCategory,
				IsAutoCategory = autoCategory,
				Kcal = product.Kcal,
				Protein = product.Protein,
				Fat = product.Fat,
				Carb = product.Carb,
				DefaultUnit = product.DefaultUnit,
				UnitSize = product.UnitSize,
				PurchaseCount = summary.Count,
				LastPurchaseAt = summary.LastPurchaseAt
			});
		}

		return result
			.OrderByDescending(x => x.PurchaseCount)
			.ThenBy(x => x.Name)
			.ToList();
	}

	public async Task<ProductInfo?> GetAsync(Guid id, CancellationToken ct = default)
	{
		var product = await db.Products
			.AsNoTracking()
			.FirstOrDefaultAsync(x => x.Id == id, ct);
		if (product is null)
			return null;

		var purchases = await LoadPurchaseSummaryAsync(ct);
		var summary = purchases.GetValueOrDefault(id) ?? PurchaseSummary.Empty;

		return new ProductInfo
		{
			Id = product.Id,
			Name = product.DisplayName,
			Category = string.IsNullOrWhiteSpace(product.Category)
				? ProductCategoryClassifier.Classify(product.DisplayName)
				: product.Category,
			IsAutoCategory = string.IsNullOrWhiteSpace(product.Category),
			IsIgnored = product.IsIgnored,
			Kcal = product.Kcal,
			Protein = product.Protein,
			Fat = product.Fat,
			Carb = product.Carb,
			DefaultUnit = product.DefaultUnit,
			UnitSize = product.UnitSize,
			ShelfLifeDays = product.ShelfLifeDays,
			PurchaseCount = summary.Count,
			LastPurchaseAt = summary.LastPurchaseAt,
			NameAliases = product.NameAliases
		};
	}

	public async Task<bool> UpdateCategoryAsync(Guid id, string? category, CancellationToken ct = default)
	{
		var product = await db.Products.FirstOrDefaultAsync(x => x.Id == id, ct);
		if (product is null)
			return false;

		product.Category = string.IsNullOrWhiteSpace(category) ? null : category.Trim();
		product.UpdatedAt = DateTime.UtcNow;
		await db.SaveChangesAsync(ct);
		return true;
	}

	private async Task<Dictionary<Guid, PurchaseSummary>> LoadPurchaseSummaryAsync(CancellationToken ct)
	{
		var user = await currentUser.GetUserAsync(ct);
		if (user?.GroupId is null)
			return [];

		var accountIds = await db.EmailAccounts
			.Where(x => x.GroupId == user.GroupId)
			.Select(x => x.Id)
			.ToListAsync(ct);

		var rows = await db.ReceiptItems
			.AsNoTracking()
			.Where(x => x.ProductId != null
				&& !x.Receipt.IsDeleted
				&& accountIds.Contains(x.Receipt.EmailAccountId))
			.Select(x => new
			{
				ProductId = x.ProductId!.Value,
				x.Receipt.PurchaseAt
			})
			.ToListAsync(ct);

		return rows
			.GroupBy(x => x.ProductId)
			.ToDictionary(
				x => x.Key,
				x => new PurchaseSummary(
					x.Count(),
					x.Max(y => y.PurchaseAt)?.ToLocalTime()));
	}

	private sealed record PurchaseSummary(int Count, DateTime? LastPurchaseAt)
	{
		public static readonly PurchaseSummary Empty = new(0, null);
	}
}
