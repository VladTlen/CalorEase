using Application.DTOs;
using Application.Interfaces.Services;
using Domain.Enums;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Infrastucture.External;

public sealed class OpenRouterTavilyProductLookup(
	HttpClient httpClient,
	ILogger<OpenRouterTavilyProductLookup> logger) : IProductLookup
{
	private const string DefaultModel = "meta-llama/llama-3.3-70b-instruct:free";
	private const string TavilyEndpoint = "https://api.tavily.com/search";
	private const string OpenRouterEndpoint = "https://openrouter.ai/api/v1/chat/completions";

	public async Task<ProductLookupResult?> FindAsync(string rawName, CancellationToken ct = default)
	{
		var tavilyKey = RequireEnvironment("TAVILY_API_KEY");
		var openRouterKey = RequireEnvironment("OPENROUTER_API_KEY");
		var model = Environment.GetEnvironmentVariable("OPENROUTER_MODEL");
		if (string.IsNullOrWhiteSpace(model))
			model = DefaultModel;

		var sources = await SearchAsync(rawName, tavilyKey, ct);
		if (sources.Count == 0)
		{
			logger.LogInformation("ProductLookup: нет результатов Tavily для {RawName}.", rawName);
			return null;
		}

		var content = await AskModelAsync(rawName, sources, model, openRouterKey, ct);
		var json = ExtractJsonObject(content);
		if (json is null)
		{
			logger.LogWarning("ProductLookup: LLM вернул не JSON для {RawName}.", rawName);
			return null;
		}

		LlmProduct? data;
		try
		{
			data = JsonSerializer.Deserialize<LlmProduct>(json, new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true,
				NumberHandling = JsonNumberHandling.AllowReadingFromString
			});
		}
		catch (JsonException ex)
		{
			logger.LogWarning(ex, "ProductLookup: не удалось разобрать JSON для {RawName}.", rawName);
			return null;
		}

		return Validate(rawName, data, sources);
	}

	private async Task<List<TavilySource>> SearchAsync(string rawName, string apiKey, CancellationToken ct)
	{
		var query = $"{rawName} кбжу 100 г состав белки жиры углеводы калорийность";
		var body = new Dictionary<string, object?>
		{
			["query"] = query,
			["search_depth"] = "basic",
			["max_results"] = 5,
			["include_answer"] = false,
			["include_raw_content"] = false
		};

		using var request = new HttpRequestMessage(HttpMethod.Post, TavilyEndpoint)
		{
			Content = JsonContent.Create(body)
		};
		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

		using var response = await httpClient.SendAsync(request, ct);
		if (!response.IsSuccessStatusCode)
		{
			var error = await response.Content.ReadAsStringAsync(ct);
			throw new HttpRequestException($"Tavily вернул {(int)response.StatusCode}: {error}");
		}

		var payload = await response.Content.ReadFromJsonAsync<TavilyResponse>(cancellationToken: ct);
		return payload?.Results?
			.Where(x => !string.IsNullOrWhiteSpace(x.Url) && !string.IsNullOrWhiteSpace(x.Content))
			.Select(x => new TavilySource
			{
				Title = x.Title ?? "",
				Url = x.Url!,
				Content = x.Content!
			})
			.Take(5)
			.ToList() ?? [];
	}

	private async Task<string> AskModelAsync(
		string rawName,
		IReadOnlyList<TavilySource> sources,
		string model,
		string apiKey,
		CancellationToken ct)
	{
		var sourceText = new StringBuilder();
		for (var index = 0; index < sources.Count; index++)
		{
			var source = sources[index];
			sourceText.AppendLine($"[{index + 1}] {source.Title}");
			sourceText.AppendLine($"URL: {source.Url}");
			sourceText.AppendLine(Truncate(source.Content, 1500));
			sourceText.AppendLine();
		}

		var prompt = $$"""
			Определи пищевую ценность продукта по названию из чека.
			Название: "{{rawName}}"

			Используй только предоставленные источники. Не придумывай данные.
			Верни только JSON без markdown и пояснений:
			{
			  "displayName": "нормальное название продукта",
			  "aliases": ["варианты названия"],
			  "kcal": 0,
			  "protein": 0,
			  "fat": 0,
			  "carb": 0,
			  "defaultUnit": "Gram|Kilogram|Milliliter|Liter|Piece",
			  "unitSize": 100,
			  "shelfLifeDays": null,
			  "sourceUrl": "URL источника",
			  "confidence": 0.0
			}

			Правила:
			- КБЖУ указывай на 100 г или 100 мл.
			- Если компонент известен и равен нулю (например, белки и углеводы у растительного масла), верни 0.
			- Если данных о компоненте нет, верни null.
			- Для штучного товара defaultUnit = "Piece" и unitSize = вес/объём одной штуки.
			- sourceUrl должен быть одним из URL выше.
			- confidence от 0 до 1.

			Источники:
			{{sourceText}}
			""";

		var body = new
		{
			model,
			messages = new[]
			{
				new
				{
					role = "system",
					content = "Ты извлекаешь пищевую ценность продуктов и возвращаешь только валидный JSON."
				},
				new
				{
					role = "user",
					content = prompt
				}
			},
			temperature = 0,
			max_tokens = 700
		};

		using var request = new HttpRequestMessage(HttpMethod.Post, OpenRouterEndpoint)
		{
			Content = JsonContent.Create(body)
		};
		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
		request.Headers.TryAddWithoutValidation("HTTP-Referer", "https://calorease.local");
		request.Headers.TryAddWithoutValidation("X-Title", "CalorEase");

		using var response = await httpClient.SendAsync(request, ct);
		var responseText = await response.Content.ReadAsStringAsync(ct);
		if (!response.IsSuccessStatusCode)
			throw new HttpRequestException($"OpenRouter вернул {(int)response.StatusCode}: {responseText}");

		using var document = JsonDocument.Parse(responseText);
		return document.RootElement
			.GetProperty("choices")[0]
			.GetProperty("message")
			.GetProperty("content")
			.GetString() ?? "";
	}

	private static ProductLookupResult? Validate(
		string rawName,
		LlmProduct? data,
		IReadOnlyList<TavilySource> sources)
	{
		if (data is null || string.IsNullOrWhiteSpace(data.DisplayName))
			return null;

		if (data.Kcal is null || data.Protein is null || data.Fat is null || data.Carb is null)
			return null;

		var kcal = data.Kcal.Value;
		var protein = data.Protein.Value;
		var fat = data.Fat.Value;
		var carb = data.Carb.Value;

		if (kcal is < 0 or > 900
			|| protein is < 0 or > 100
			|| fat is < 0 or > 100
			|| carb is < 0 or > 100)
			return null;

		if (protein + fat + carb > 100.5)
			return null;

		var calculatedKcal = 4 * protein + 9 * fat + 4 * carb;
		if (kcal > 0 && Math.Abs(calculatedKcal - kcal) > Math.Max(30, kcal * 0.35))
			return null;

		if (!TryParseUnit(data.DefaultUnit, out var unit) || unit == UnitSizeType.None)
			return null;

		if (unit == UnitSizeType.Piece && (data.UnitSize is null or <= 0))
			return null;

		if (!Uri.TryCreate(data.SourceUrl, UriKind.Absolute, out var sourceUri)
			|| (sourceUri.Scheme != Uri.UriSchemeHttp && sourceUri.Scheme != Uri.UriSchemeHttps))
			return null;

		if (data.Confidence is null or < 0.6)
			return null;

		return new ProductLookupResult
		{
			DisplayName = data.DisplayName.Trim(),
			Aliases = data.Aliases?
				.Where(x => !string.IsNullOrWhiteSpace(x))
				.Select(x => x.Trim())
				.Distinct(StringComparer.OrdinalIgnoreCase)
				.ToList() ?? new List<string>(),
			Kcal = kcal,
			Protein = protein,
			Fat = fat,
			Carb = carb,
			DefaultUnit = unit,
			UnitSize = data.UnitSize is > 0 ? data.UnitSize : null,
			ShelfLifeDays = data.ShelfLifeDays is > 0 ? data.ShelfLifeDays : null,
			SourceUrl = data.SourceUrl!,
			Confidence = data.Confidence.Value
		};
	}

	private static bool TryParseUnit(string? value, out UnitSizeType unit)
	{
		unit = UnitSizeType.None;
		if (string.IsNullOrWhiteSpace(value))
			return false;

		if (Enum.TryParse(value, ignoreCase: true, out unit) && unit != UnitSizeType.None)
			return true;

		unit = value.Trim().ToLowerInvariant() switch
		{
			"г" or "g" => UnitSizeType.Gram,
			"кг" or "kg" => UnitSizeType.Kilogram,
			"мл" or "ml" => UnitSizeType.Milliliter,
			"л" or "l" => UnitSizeType.Liter,
			"шт" or "piece" or "pcs" => UnitSizeType.Piece,
			_ => UnitSizeType.None
		};

		return unit != UnitSizeType.None;
	}

	private static string RequireEnvironment(string name)
	{
		var value = Environment.GetEnvironmentVariable(name);
		if (string.IsNullOrWhiteSpace(value))
			throw new InvalidOperationException($"{name} не задан. Проверьте переменные окружения Filler'а.");
		return value;
	}

	private static string? ExtractJsonObject(string? content)
	{
		if (string.IsNullOrWhiteSpace(content))
			return null;

		var start = content.IndexOf('{');
		var end = content.LastIndexOf('}');
		return start >= 0 && end > start ? content[start..(end + 1)] : null;
	}

	private static string Truncate(string value, int maxLength) =>
		value.Length <= maxLength ? value : value[..maxLength];

	public sealed class TavilyResponse
	{
		public List<TavilyResult>? Results { get; set; }
	}

	public sealed class TavilyResult
	{
		public string? Title { get; set; }
		public string? Url { get; set; }
		public string? Content { get; set; }
	}

	private sealed class TavilySource
	{
		public string Title { get; set; } = "";
		public string Url { get; set; } = "";
		public string Content { get; set; } = "";
	}

	public sealed class LlmProduct
	{
		public string? DisplayName { get; set; }
		public List<string>? Aliases { get; set; }
		public double? Kcal { get; set; }
		public double? Protein { get; set; }
		public double? Fat { get; set; }
		public double? Carb { get; set; }
		public string? DefaultUnit { get; set; }
		public double? UnitSize { get; set; }
		public int? ShelfLifeDays { get; set; }
		public string? SourceUrl { get; set; }
		public double? Confidence { get; set; }
	}
}
