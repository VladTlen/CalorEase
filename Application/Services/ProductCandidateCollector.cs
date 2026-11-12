using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public sealed class ProductCandidateCollector(
	IReceiptRepository receiptRepository,
	IProductCandidateRepository candidateRepository,
	IProductNameNormalizer normalizer,
	IProductFoodFilter foodFilter,
	ILogger<ProductCandidateCollector> logger) : IProductCandidateCollector
{
	public async Task<int> CollectAsync(CancellationToken ct = default)
	{
		var items = await receiptRepository.GetUnmatchedItemsAsync(ct);
		var foodItems = items
			.Where(i => foodFilter.IsFood(i.RawName))
			.ToList();

		var groups = foodItems
			.Where(i => !string.IsNullOrWhiteSpace(i.RawName))
			.Select(i => new
			{
				i.RawName,
				NormalizedName = normalizer.Normalize(i.RawName).Trim().ToLowerInvariant()
			})
			.Where(x => x.NormalizedName.Length > 0)
			.GroupBy(x => x.NormalizedName, StringComparer.OrdinalIgnoreCase)
			.ToList();

		var existing = await candidateRepository.GetAllAsync(ct);
		var existingByKey = existing.ToDictionary(
			x => x.NormalizedName,
			StringComparer.OrdinalIgnoreCase);
		var now = DateTime.UtcNow;
		var newCandidates = new List<ProductCandidateEntity>();

		foreach (var group in groups)
		{
			if (existingByKey.TryGetValue(group.Key, out var candidate))
			{
				candidate.Occurrences = group.Count();
				candidate.LastSeenAt = now;
				candidate.UpdatedAt = now;
			}
			else
			{
				newCandidates.Add(new ProductCandidateEntity
				{
					NormalizedName = group.Key,
					RawName = group.First().RawName,
					Status = ProductCandidateStatus.Pending,
					Occurrences = group.Count(),
					FirstSeenAt = now,
					LastSeenAt = now,
					CreatedAt = now,
					UpdatedAt = now
				});
			}
		}

		var currentKeys = groups
			.Select(x => x.Key)
			.ToHashSet(StringComparer.OrdinalIgnoreCase);

		foreach (var candidate in existing)
		{
			if (!currentKeys.Contains(candidate.NormalizedName))
			{
				candidate.Occurrences = 0;
				candidate.UpdatedAt = now;

				if (!foodFilter.IsFood(candidate.RawName))
					candidate.Status = ProductCandidateStatus.Ignored;
			}
		}

		if (newCandidates.Count > 0)
			await candidateRepository.AddRangeAsync(newCandidates, ct);

		await candidateRepository.SaveChangesAsync(ct);

		logger.LogInformation(
			"ProductCandidateCollector: несматченных позиций {Items}, пищевых {FoodItems}, названий {Names}, новых {New}.",
			items.Count,
			foodItems.Count,
			groups.Count,
			newCandidates.Count);

		return groups.Count;
	}
}
