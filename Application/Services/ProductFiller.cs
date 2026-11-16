using Application.DTOs;
using Application.Exceptions;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public sealed class ProductFiller(
	IProductCandidateRepository candidateRepository,
	IProductRepository productRepository,
	IReceiptRepository receiptRepository,
	IProductLookup productLookup,
	IProductNameNormalizer normalizer,
	ILogger<ProductFiller> logger) : IProductFiller
{
	public async Task<int> FillAsync(int maxCandidates, CancellationToken ct = default)
	{
		if (maxCandidates <= 0)
			return 0;

		var candidates = await candidateRepository.GetAllAsync(ct);
		var pending = candidates
			.Where(x => x.Status == ProductCandidateStatus.Pending)
			.OrderByDescending(x => x.Occurrences)
			.ThenBy(x => x.RawName)
			.Take(maxCandidates)
			.ToList();

		if (pending.Count == 0)
			return 0;

		var unmatchedItems = await receiptRepository.GetUnmatchedItemsForUpdateAsync(ct);
		var itemsByKey = unmatchedItems
			.Where(x => !string.IsNullOrWhiteSpace(x.RawName))
			.GroupBy(
				x => Normalize(x.RawName),
				StringComparer.OrdinalIgnoreCase)
			.Where(g => g.Key.Length > 0)
			.ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

		var processed = 0;

		foreach (var candidate in pending)
		{
			candidate.Attempts++;
			candidate.UpdatedAt = DateTime.UtcNow;

			try
			{
				var result = await productLookup.FindAsync(candidate.RawName, ct);
				if (result is null)
					throw new ProductLookupValidationException("Источник не дал пригодный результат.");

				var product = new ProductEntity
				{
					DisplayName = Truncate(result.DisplayName, 200),
					NameAliases = BuildAliases(candidate.RawName, result),
					Kcal = result.Kcal,
					Protein = result.Protein,
					Fat = result.Fat,
					Carb = result.Carb,
					DefaultUnit = result.DefaultUnit,
					UnitSize = result.UnitSize,
					ShelfLifeDays = result.ShelfLifeDays,
					IsActive = true,
					IsIgnored = false,
					UpdatedAt = DateTime.UtcNow
				};

				await productRepository.AddAsync(product, ct);

				if (itemsByKey.TryGetValue(candidate.NormalizedName, out var items))
				{
					foreach (var item in items)
					{
						item.ProductId = product.Id;
						item.Status = ProcessingStatus.Matched;
					}
				}

				candidate.ProductId = product.Id;
				candidate.Status = ProductCandidateStatus.Filled;
				candidate.Occurrences = 0;
				candidate.LastError = null;
				candidate.SourceUrl = result.SourceUrl;
				candidate.LookupModel = result.Model;
				candidate.Confidence = result.Confidence;
				candidate.FilledAt = DateTime.UtcNow;
				candidate.UpdatedAt = DateTime.UtcNow;

				await candidateRepository.SaveChangesAsync(ct);
				processed++;

				logger.LogInformation(
					"ProductFiller: создан продукт {ProductName} для {RawName}.",
					product.DisplayName,
					candidate.RawName);
			}
			catch (ProductLookupValidationException ex)
			{
				candidate.Status = ProductCandidateStatus.NeedsReview;
				candidate.LastError = Truncate(ex.Message, 2000);
				candidate.UpdatedAt = DateTime.UtcNow;
				logger.LogInformation(
					"ProductFiller: {RawName} отправлен в NeedsReview: {Reason}",
					candidate.RawName,
					ex.Message);

				await candidateRepository.SaveChangesAsync(ct);
				continue;
			}
			catch (HttpRequestException ex) when (ex.Message.Contains("429", StringComparison.Ordinal))
			{
				candidate.Status = ProductCandidateStatus.Pending;
				candidate.LastError = Truncate(ex.Message, 2000);
				candidate.UpdatedAt = DateTime.UtcNow;
				logger.LogWarning(
					"ProductFiller: {RawName} отложен из-за 429, повторим позже.",
					candidate.RawName);

				await candidateRepository.SaveChangesAsync(ct);
				break;
			}
			catch (Exception ex)
			{
				candidate.Status = ProductCandidateStatus.Failed;
				candidate.LastError = Truncate(ex.Message, 2000);
				candidate.UpdatedAt = DateTime.UtcNow;
				logger.LogError(ex, "ProductFiller: ошибка для {RawName}.", candidate.RawName);

				try
				{
					await candidateRepository.SaveChangesAsync(ct);
				}
				catch (Exception saveEx)
				{
					logger.LogError(saveEx, "ProductFiller: не удалось сохранить статус ошибки.");
				}

				break;
			}
		}

		return processed;
	}

	private string Normalize(string rawName) =>
		normalizer.Normalize(rawName).Trim().ToLowerInvariant();

	private static List<string> BuildAliases(string rawName, ProductLookupResult result)
	{
		return new[] { rawName, result.DisplayName }
			.Concat(result.Aliases)
			.Where(x => !string.IsNullOrWhiteSpace(x))
			.Select(x => x.Trim())
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.ToList();
	}

	private static string Truncate(string value, int maxLength) =>
		value.Length <= maxLength ? value : value[..maxLength];
}
