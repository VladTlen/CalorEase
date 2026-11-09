using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using FuzzySharp;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace Products;

public class ProductMatcher : IProductMatcher
{
	private readonly IProductRepository _productRepository;
	private readonly IProductNameNormalizer _normalizer;
	private readonly int _minSimilarity;
	private readonly ILogger<ProductMatcher>? _logger;

	private readonly ConcurrentDictionary<string, ProductEntity> _index = new(StringComparer.OrdinalIgnoreCase);
	private readonly SemaphoreSlim _lock = new(1, 1);
	private bool _initialized;

	public ProductMatcher(
		IProductRepository productRepository,
		IProductNameNormalizer normalizer,
		int minSimilarity = 65,
		ILogger<ProductMatcher>? logger = null)
	{
		_productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
		_normalizer = normalizer ?? throw new ArgumentNullException(nameof(normalizer));
		_minSimilarity = minSimilarity;
		_logger = logger;
	}

	/// <summary>
	/// Выполняет матчинг входной строки с продуктами.
	/// Сначала точное совпадение по нормализованному имени, затем нечёткое.
	/// </summary>
	public async Task<ProductMatchResult> MatchAsync(string input, CancellationToken ct = default)
	{
		if (string.IsNullOrWhiteSpace(input))
			return new ProductMatchResult { Score = 0 };

		await EnsureInitializedAsync(ct);

		var normalizedInput = _normalizer.Normalize(input);
		if (string.IsNullOrWhiteSpace(normalizedInput))
			return new ProductMatchResult { Score = 0 };

		// 1. Точное совпадение
		if (_index.TryGetValue(normalizedInput, out var exactProduct))
		{
			return new ProductMatchResult
			{
				ProductId = exactProduct.Id,
				BestMatch = exactProduct.DisplayName,
				Score = 100,
				ShelfLifeDays = exactProduct.ShelfLifeDays
			};
		}

		// 2. Нечёткое совпадение (если индекс не пуст)
		if (_index.IsEmpty)
			return new ProductMatchResult { Score = 0 };

		// Вычисляем лучший результат среди всех ключей
		ProductEntity? bestProduct = null;
		var bestScore = int.MinValue;

		foreach (var kvp in _index)
		{
			var score = Fuzz.TokenSortRatio(normalizedInput, kvp.Key);
			if (score > bestScore)
			{
				bestScore = score;
				bestProduct = kvp.Value;
			}
		}

		if (bestProduct != null && bestScore >= _minSimilarity)
		{
			return new ProductMatchResult
			{
				ProductId = bestProduct.Id,
				BestMatch = bestProduct.DisplayName,
				Score = bestScore,
				ShelfLifeDays = bestProduct.ShelfLifeDays
			};
		}

		return new ProductMatchResult { Score = 0 };
	}

	/// <summary>
	/// Инициализирует кеш, загружая активные продукты из БД.
	/// </summary>
	private async Task EnsureInitializedAsync(CancellationToken ct)
	{
		if (_initialized) return;

		await _lock.WaitAsync(ct);
		try
		{
			if (_initialized) return;

			_logger?.LogInformation("🔄 Загрузка справочника продуктов в кеш...");
			var products = await _productRepository.GetProductsAsync(ct);
			_logger?.LogInformation($"📦 Загружено {products.Count} активных продуктов");

			int aliasesIndexed = 0;
			foreach (var product in products)
			{
				// Индексируем все алиасы (это список нормализованных строк)
				if (product.NameAliases != null)
				{
					foreach (var alias in product.NameAliases)
					{
						// Алиасы уже должны быть нормализованы, но на всякий случай ещё раз прогоним
						var normalizedAlias = _normalizer.Normalize(alias);
						if (!string.IsNullOrWhiteSpace(normalizedAlias))
							_index.TryAdd(normalizedAlias, product);

						aliasesIndexed++;
					}
				}

				// Если алиасов нет, добавим нормализованное DisplayName как fallback
				if (product.NameAliases == null || product.NameAliases.Count == 0)
				{
					var normalizedDisplay = _normalizer.Normalize(product.DisplayName);
					if (!string.IsNullOrWhiteSpace(normalizedDisplay))
						_index.TryAdd(normalizedDisplay, product);

					aliasesIndexed++;
				}
			}

			_logger?.LogInformation($"✅ Кеш инициализирован: загружено {products.Count} продуктов, {aliasesIndexed} алиасов");
			_initialized = true;
		}
		catch (Exception ex)
		{
			_logger?.LogError(ex, "❌ Ошибка при инициализации кеша продуктов");
			throw;
		}
		finally
		{
			_lock.Release();
		}
	}

	/// <summary>
	/// Принудительно обновляет кеш (например, после изменения справочника продуктов).
	/// </summary>
	public async Task RefreshAsync(CancellationToken ct = default)
	{
		await _lock.WaitAsync(ct);
		try
		{
			_logger?.LogInformation("🔄 Принудительное обновление кеша продуктов...");
			_index.Clear();
			_initialized = false;
			_logger?.LogInformation("✅ Кеш очищен, будет перезагружен при следующем вызове");
		}
		finally
		{
			_lock.Release();
		}
	}
}
