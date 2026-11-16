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
	private const int MinScoreMargin = 8;
	private const double MinTokenCoverage = 0.60;

	private readonly IProductRepository _productRepository;
	private readonly IProductNameNormalizer _normalizer;
	private readonly int _minSimilarity;
	private readonly ILogger<ProductMatcher>? _logger;

	private readonly ConcurrentDictionary<string, List<IndexedProduct>> _byAlias = new(StringComparer.OrdinalIgnoreCase);
	private readonly ConcurrentDictionary<string, List<IndexedProduct>> _byBaseName = new(StringComparer.OrdinalIgnoreCase);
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
	/// Матчит название из чека с продуктом.
	///
	/// Порядок:
	/// 1. Точное совпадение полного нормализованного названия/алиаса.
	/// 2. Точное совпадение базового названия без веса/жирности.
	/// 3. Нечёткое сходство с обязательной проверкой жирности и фасовки.
	///
	/// Если кандидатов несколько или лучший результат слишком близок ко второму,
	/// матч не выдаётся: лучше отправить позицию в NeedsReview, чем привязать не тот продукт.
	/// </summary>
	public async Task<ProductMatchResult> MatchAsync(string input, CancellationToken ct = default)
	{
		if (string.IsNullOrWhiteSpace(input))
			return new ProductMatchResult { Score = 0 };

		await EnsureInitializedAsync(ct);

		var normalizedInput = _normalizer.Normalize(input);
		if (string.IsNullOrWhiteSpace(normalizedInput))
			return new ProductMatchResult { Score = 0 };

		var inputInfo = ProductNameParser.Parse(normalizedInput);

		// 1. Полное имя/алиас.
		var exactCandidates = GetCompatibleCandidates(_byAlias, inputInfo.Normalized, inputInfo);
		if (exactCandidates.Count > 0)
		{
			var exactMatch = SelectSingleProduct(exactCandidates, inputInfo);
			if (exactMatch is not null)
				return ToResult(exactMatch, score: 100);

			// Одно и то же полное имя у нескольких продуктов — не угадываем.
			return new ProductMatchResult { Score = 0 };
		}
		else if (_byAlias.ContainsKey(inputInfo.Normalized))
		{
			// Такое имя есть, но это другой объём/жирность. Не подменяем его похожим продуктом.
			return new ProductMatchResult { Score = 0 };
		}

		// 2. Базовое имя без размера упаковки и жирности.
		var baseCandidates = string.IsNullOrWhiteSpace(inputInfo.BaseName)
			? new List<IndexedProduct>()
			: GetCompatibleCandidates(_byBaseName, inputInfo.BaseName, inputInfo);

		if (baseCandidates.Count > 0)
		{
			var baseMatch = SelectSingleProduct(baseCandidates, inputInfo);
			if (baseMatch is not null)
				return ToResult(baseMatch, score: 96);

			// Базовое имя есть у нескольких продуктов, а различитель не даёт одного ответа.
			return new ProductMatchResult { Score = 0 };
		}
		else if (!string.IsNullOrWhiteSpace(inputInfo.BaseName)
				 && _byBaseName.ContainsKey(inputInfo.BaseName))
		{
			// Базовое имя найдено, но все варианты отличаются по фасовке/жирности.
			return new ProductMatchResult { Score = 0 };
		}

		// 3. Нечёткий fallback только среди структурно совместимых продуктов.
		var scored = new Dictionary<Guid, (IndexedProduct Entry, int Score)>();
		foreach (var entry in GetAllIndexedProducts())
		{
			if (!IsCompatible(inputInfo, entry.Info))
				continue;

			// Одного сходства по общей категории мало: «яблоки Гренни Смит»
			// не должно превращаться в «яблоки Голден» только из-за слова «яблоки».
			if (TokenCoverage(inputInfo.BaseName, entry.Info.BaseName) < MinTokenCoverage)
				continue;

			var fullScore = Fuzz.TokenSortRatio(inputInfo.Normalized, entry.Info.Normalized);
			var baseScore = string.IsNullOrWhiteSpace(entry.Info.BaseName)
				? 0
				: Fuzz.TokenSortRatio(inputInfo.BaseName, entry.Info.BaseName);
			var score = Math.Max(fullScore, baseScore);

			if (score < _minSimilarity)
				continue;

			if (!scored.TryGetValue(entry.Product.Id, out var current) || score > current.Score)
				scored[entry.Product.Id] = (entry, score);
		}

		if (scored.Count == 0)
			return new ProductMatchResult { Score = 0 };

		var ranked = scored.Values
			.OrderByDescending(x => x.Score)
			.ThenBy(x => x.Entry.Product.DisplayName)
			.ToList();

		var best = ranked[0];
		if (best.Score < _minSimilarity)
			return new ProductMatchResult { Score = 0 };

		// Если два разных продукта почти одинаковы — не угадываем.
		if (ranked.Count > 1 && best.Score - ranked[1].Score < MinScoreMargin)
		{
			_logger?.LogInformation(
				"Матчинг '{Input}' неоднозначен: '{First}'={FirstScore}, '{Second}'={SecondScore}",
				input, best.Entry.Product.DisplayName, best.Score, ranked[1].Entry.Product.DisplayName, ranked[1].Score);
			return new ProductMatchResult { Score = 0 };
		}

		return ToResult(best.Entry, best.Score);
	}

	private static ProductMatchResult ToResult(IndexedProduct entry, int score) =>
		new()
		{
			ProductId = entry.Product.Id,
			BestMatch = entry.Product.DisplayName,
			Score = score,
			ShelfLifeDays = entry.Product.ShelfLifeDays
		};

	private static IndexedProduct? SelectSingleProduct(
		IReadOnlyList<IndexedProduct> candidates,
		ProductNameInfo input)
	{
		var uniqueProducts = candidates
			.Where(x => IsCompatible(input, x.Info))
			.GroupBy(x => x.Product.Id)
			.Select(g => g.First())
			.ToList();

		return uniqueProducts.Count == 1 ? uniqueProducts[0] : null;
	}

	private static List<IndexedProduct> GetCompatibleCandidates(
		ConcurrentDictionary<string, List<IndexedProduct>> index,
		string key,
		ProductNameInfo input)
	{
		if (string.IsNullOrWhiteSpace(key) || !index.TryGetValue(key, out var candidates))
			return new List<IndexedProduct>();

		return candidates
			.Where(x => IsCompatible(input, x.Info))
			.GroupBy(x => x.Product.Id)
			.Select(g => g.First())
			.ToList();
	}

	/// <summary>
	/// Жирность и фасовка — жёсткие ограничители.
	/// Если параметр известен с обеих сторон и отличается, продукт не подходит.
	/// Если одна сторона не знает параметр, сравнение по нему не блокируется.
	/// </summary>
	private static double TokenCoverage(string inputBaseName, string candidateBaseName)
	{
		if (string.IsNullOrWhiteSpace(inputBaseName) || string.IsNullOrWhiteSpace(candidateBaseName))
			return 0;

		var inputTokens = inputBaseName
			.Split(' ', StringSplitOptions.RemoveEmptyEntries)
			.Where(x => x.Length > 1)
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.ToList();
		var candidateTokens = candidateBaseName
			.Split(' ', StringSplitOptions.RemoveEmptyEntries)
			.Where(x => x.Length > 1)
			.ToHashSet(StringComparer.OrdinalIgnoreCase);

		if (inputTokens.Count == 0)
			return 0;

		return (double)inputTokens.Count(candidateTokens.Contains) / inputTokens.Count;
	}

	private static bool IsCompatible(ProductNameInfo input, ProductNameInfo candidate)
	{
		if (input.FatPercent.HasValue && candidate.FatPercent.HasValue &&
			Math.Abs(input.FatPercent.Value - candidate.FatPercent.Value) > 0.05)
			return false;

		if (input.PackageSize.HasValue && candidate.PackageSize.HasValue)
		{
			if (input.PackageDimension != candidate.PackageDimension)
				return false;

			if (Math.Abs(input.PackageSize.Value - candidate.PackageSize.Value) > 0.01)
				return false;
		}

		return true;
	}

	private IEnumerable<IndexedProduct> GetAllIndexedProducts() =>
		_byAlias.Values.SelectMany(x => x);

	private async Task EnsureInitializedAsync(CancellationToken ct)
	{
		if (_initialized)
			return;

		await _lock.WaitAsync(ct);
		try
		{
			if (_initialized)
				return;

			_logger?.LogInformation("🔄 Загрузка справочника продуктов в кеш...");
			var products = await _productRepository.GetProductsAsync(ct);
			_logger?.LogInformation($"📦 Загружено {products.Count} активных продуктов");

			foreach (var product in products)
			{
				var names = new List<string>();
				if (product.NameAliases is { Count: > 0 })
					names.AddRange(product.NameAliases);
				names.Add(product.DisplayName);

				foreach (var alias in names.Distinct(StringComparer.OrdinalIgnoreCase))
				{
					var normalized = _normalizer.Normalize(alias);
					if (string.IsNullOrWhiteSpace(normalized))
						continue;

					var info = ProductNameParser.Parse(normalized);
					var entry = new IndexedProduct(product, info);
					AddToIndex(_byAlias, info.Normalized, entry);

					if (!string.IsNullOrWhiteSpace(info.BaseName))
						AddToIndex(_byBaseName, info.BaseName, entry);
				}
			}

			_logger?.LogInformation(
				"✅ Кеш инициализирован: {Products} продуктов, {Aliases} полных ключей, {BaseNames} базовых имён",
				products.Count, _byAlias.Count, _byBaseName.Count);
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

	private static void AddToIndex(
		ConcurrentDictionary<string, List<IndexedProduct>> index,
		string key,
		IndexedProduct entry)
	{
		var list = index.GetOrAdd(key, _ => new List<IndexedProduct>());
		lock (list)
		{
			if (!list.Any(x =>
					x.Product.Id == entry.Product.Id &&
					string.Equals(x.Info.Normalized, entry.Info.Normalized, StringComparison.OrdinalIgnoreCase)))
				list.Add(entry);
		}
	}

	public async Task RefreshAsync(CancellationToken ct = default)
	{
		await _lock.WaitAsync(ct);
		try
		{
			_logger?.LogInformation("🔄 Принудительное обновление кеша продуктов...");
			_byAlias.Clear();
			_byBaseName.Clear();
			_initialized = false;
			_logger?.LogInformation("✅ Кеш очищен, будет перезагружен при следующем вызове");
		}
		finally
		{
			_lock.Release();
		}
	}

	private sealed record IndexedProduct(ProductEntity Product, ProductNameInfo Info);
}
