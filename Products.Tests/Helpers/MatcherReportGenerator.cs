using Application.Interfaces.Repositories;
using Domain.Entities;
using Products.Tests.Models;
using System.Text.Json;

namespace Products.Tests.Helpers;

public class MatcherReportGenerator
{
	private readonly string _inputJsonPath;
	private readonly string _referenceJsonPath;
	private readonly string _outputTxtPath;
	private readonly int _threshold;

	public MatcherReportGenerator(string inputJsonPath, string referenceJsonPath, string outputTxtPath, int threshold = 70)
	{
		_inputJsonPath = inputJsonPath;
		_referenceJsonPath = referenceJsonPath;
		_outputTxtPath = outputTxtPath;
		_threshold = threshold;
	}

	public void GenerateReport()
	{
		var inputJson = File.ReadAllText(_inputJsonPath);
		var inputItems = JsonSerializer.Deserialize<List<ProductNameFixture>>(inputJson);
		if (inputItems == null || inputItems.Count == 0)
			throw new InvalidOperationException("Не удалось загрузить исходные данные.");

		var referenceJson = File.ReadAllText(_referenceJsonPath);
		var referenceItems = JsonSerializer.Deserialize<List<ProductNameFixture>>(referenceJson);
		if (referenceItems == null || referenceItems.Count == 0)
			throw new InvalidOperationException("Не удалось загрузить эталонные данные.");

		var normalizer = new ProductNameNormalizer();

		// Нормализуем оба списка (с расшифровкой сокращений)
		var inputNormalized = inputItems.Select(item => normalizer.Normalize(item.RawName)).ToList();
		var referenceNormalized = referenceItems.Select(item => normalizer.Normalize(item.RawName)).Distinct().OrderBy(x => x).ToList();

		var products = referenceNormalized
			.Select(name => new ProductEntity
			{
				Id = Guid.NewGuid(),
				DisplayName = name,
				NameAliases = new List<string> { name }
			})
			.ToList();
		var matcher = new ProductMatcher(
			new InMemoryProductRepository(products),
			normalizer,
			minSimilarity: _threshold);

		using var writer = new StreamWriter(_outputTxtPath);
		writer.WriteLine("=== Отчёт о матчинге товаров (улучшенная нормализация) ===");
		writer.WriteLine($"Количество исходных названий: {inputNormalized.Count}");
		writer.WriteLine($"Количество эталонных названий: {referenceNormalized.Count}");
		writer.WriteLine($"Порог сходства: {_threshold}%");
		writer.WriteLine();

		foreach (var raw in inputNormalized)
		{
			var matchResult = matcher.MatchAsync(raw).GetAwaiter().GetResult();
			writer.WriteLine($"Исходное (нормализованное): {raw}");
			if (matchResult.IsMatched)
			{
				writer.WriteLine($"  → Совпало с: {matchResult.BestMatch} (сходство: {matchResult.Score}%)");
			}
			else
			{
				writer.WriteLine($"  → Совпадений не найдено (сходство ниже {_threshold}%)");
			}
			writer.WriteLine();
		}

		writer.WriteLine("=== Конец отчёта ===");
	}

	private sealed class InMemoryProductRepository(List<ProductEntity> products) : IProductRepository
	{
		public Task<List<ProductEntity>> GetActiveProductsAsync(CancellationToken cancellationToken = default) =>
			Task.FromResult(products.Where(p => p.IsActive && !p.IsIgnored).ToList());

		public Task<List<ProductEntity>> GetProductsAsync(CancellationToken cancellationToken = default) =>
			Task.FromResult(products.Where(p => !p.IsIgnored).ToList());

		public Task<ProductEntity?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
			Task.FromResult(products.FirstOrDefault(p => p.Id == id));

		public Task UpdateAsync(ProductEntity entity, CancellationToken ct = default) =>
			Task.CompletedTask;
	}
}
