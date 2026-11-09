using Application.Interfaces.Repositories;
using Microsoft.AspNetCore.Mvc;
using Shared;
using Shared.Extensions;

namespace CalorEase.WebApi.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class PurchasesController : ControllerBase
	{
		private readonly IReceiptRepository _receiptRepository;
		private readonly IProductRepository _productRepository;
		private readonly ILogger<PurchasesController> _logger;

		public PurchasesController(IReceiptRepository receiptRepository, IProductRepository productRepository, ILogger<PurchasesController> logger)
		{
			_receiptRepository = receiptRepository;
			_productRepository = productRepository;
			_logger = logger;
		}

		[HttpGet]
		public async Task<IActionResult> GetPurchases(CancellationToken ct)
		{
			// Получаем все активные продукты с их UnitSize
			var products = await _productRepository.GetActiveProductsAsync(ct);
			var productDict = products.ToDictionary(p => p.Id);

			// Получаем все позиции чеков (сгруппированные по продуктам)
			var items = await _receiptRepository.GetAllItemsAsync(ct);

			// Агрегируем: суммируем количество для каждого продукта с пересчётом в базовые единицы
			var aggregated = items
				.Where(i => i.ProductId.HasValue)
				.GroupBy(i => i.ProductId.Value)
				.Select(g =>
				{
					var product = productDict.GetValueOrDefault(g.Key);
					if (product == null) return null;

					// Суммируем количество, пересчитывая в базовые единицы (граммы/мл/шт)
					double total = 0;
					string? defaultUnit = "шт(не установлено)";
					foreach (var item in g)
					{
						if (item.Quantity == null) continue;

						switch(item.QuantityUnit)
						{
							case "кг":
								total += item.Quantity.Value;
								break;
							case "г":
								total += item.Quantity.Value;
								break;
							case "мл":
								total += item.Quantity.Value;
								break;
							case "л":
								total += item.Quantity.Value * 1000; // Переводим в миллилитры
								break;
							case "шт":
								total += item.Quantity.Value * (product.UnitSize ?? 1); // Умножаем на размер единицы продукта
								break;
							default:
								total += item.Quantity.Value;
								break;
						}

						defaultUnit = product.DefaultUnit.GetDescription();
						if(string.IsNullOrEmpty(defaultUnit) || product.DefaultUnit == Domain.Enums.UnitSizeType.None)
						{
							defaultUnit = item.QuantityUnit ?? "шт";
						}
						if((string.IsNullOrEmpty(defaultUnit) || product.UnitSize == null) && item.QuantityUnit != "кг")
						{
							_logger.LogWarning($"⚠️ для продукта {product.Id} с именем {product.DisplayName} не установлен вес/объем и единица измерения");
						}
					}


					return new ProductQuantityDto
					{
						ProductId = product.Id,
						DisplayName = product.DisplayName,
						TotalQuantity = total,
						DefaultUnit = defaultUnit
					};
				})
				.Where(dto => dto != null)
				.ToList();

			return Ok(aggregated);
		}

		[HttpGet("report-by-dates")]
		public async Task<IActionResult> GetReportByDates(DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
		{
			// Берём чеки с позициями и продуктами
			var receipts = await _receiptRepository.ReceiptsAsync();

			// Фильтрация по диапазону дат (если переданы)
			if (from.HasValue) receipts = receipts.Where(r => r.PurchaseAt.HasValue && r.PurchaseAt.Value.Date >= from.Value.Date).ToList();
			if (to.HasValue) receipts = receipts.Where(r => r.PurchaseAt.HasValue && r.PurchaseAt.Value.Date <= to.Value.Date).ToList();

			// Сбор всех позиций (date, product, amountInBase)
			var entries = new List<(DateTime date, Domain.Entities.ProductEntity product, double amountBase)>();
			foreach (var r in receipts.Where(r => r.PurchaseAt.HasValue))
			{
				var date = r.PurchaseAt!.Value.Date;
				foreach (var item in r.Items)
				{
					if (item.Product == null || item.Quantity == null) continue;
					var amountBase = ConvertToBase(item.Quantity.Value, item.QuantityUnit, item.Product); // г или мл
					entries.Add((date, item.Product, amountBase));
				}
			}

			// Группировка: по дате -> по продукту -> суммируем amountBase
			var reports = entries
				.GroupBy(e => e.date)
				.OrderByDescending(g => g.Key)
				.Select(g =>
				{
					var items = g
						.GroupBy(e => e.product.Id)
						.Select(pg =>
						{
							var product = pg.First().product;
							var totalBase = pg.Sum(x => x.amountBase); // суммарно в г/мл

							// Вычисляем отображаемое количество и единицу:
							double displayQuantity;
							string displayUnit;
							switch (product.DefaultUnit)
							{
								case Domain.Enums.UnitSizeType.Piece:
									if (product.UnitSize.HasValue && product.UnitSize.Value > 0)
									{
										displayQuantity = Math.Round(totalBase / product.UnitSize.Value, 2);
										displayUnit = "шт";
									}
									else
									{
										// нет unitSize — показываем в граммах
										displayQuantity = Math.Round(totalBase, 1);
										displayUnit = "г";
									}
									break;
								case Domain.Enums.UnitSizeType.Kilogram:
									displayQuantity = Math.Round(totalBase / 1000.0, 3);
									displayUnit = "кг";
									break;
								case Domain.Enums.UnitSizeType.Liter:
									displayQuantity = Math.Round(totalBase / 1000.0, 3);
									displayUnit = "л";
									break;
								case Domain.Enums.UnitSizeType.Milliliter:
									displayQuantity = Math.Round(totalBase, 1);
									displayUnit = "мл";
									break;
								case Domain.Enums.UnitSizeType.Gram:
								default:
									displayQuantity = Math.Round(totalBase, 1);
									displayUnit = "г";
									break;
							}

							// КБЖУ: предполагаем, что Kcal/Protein/Fat/Carb — на 100г/100мл
							double? kcal = null, protein = null, fat = null, carb = null;
							if (product.Kcal.HasValue) kcal = Math.Round(product.Kcal.Value * (totalBase / 100.0), 1);
							if (product.Protein.HasValue) protein = Math.Round(product.Protein.Value * (totalBase / 100.0), 2);
							if (product.Fat.HasValue) fat = Math.Round(product.Fat.Value * (totalBase / 100.0), 2);
							if (product.Carb.HasValue) carb = Math.Round(product.Carb.Value * (totalBase / 100.0), 2);

							return new PurchaseItemReportDto
							{
								ProductId = product.Id,
								ProductName = product.DisplayName,
								Quantity = displayQuantity,
								QuantityUnit = displayUnit,
								AmountInBase = Math.Round(totalBase, 1),
								Kcal = kcal,
								Protein = protein,
								Fat = fat,
								Carb = carb
							};
						})
						.OrderBy(p => p.ProductName)
						.ToList();

					return new ReceiptReportByDateDto
					{
						Date = g.Key,
						Items = items
					};
				})
				.ToList();

			return Ok(reports);
		}

		private static double ConvertToBase(double quantity, string? unit, Domain.Entities.ProductEntity product)
		{
			// Возвращаем массу/объём в граммах или миллилитрах
			switch (unit)
			{
				case "кг":
					return quantity * 1000.0;
				case "г":
					return quantity;
				case "л":
					return quantity * 1000.0;
				case "мл":
					return quantity;
				case "шт":
					// если для продукта задан UnitSize — считаем: количество штук * размер единицы (г/мл)
					if (product.UnitSize.HasValue) return quantity * product.UnitSize.Value;
					// иначе возвращаем количество (нужно уточнить поведение; сейчас считаем как "шт" без массы)
					return quantity;
				default:
					return quantity;
			}
		}

		// DTOs для ответа
		public class ReceiptReportByDateDto
		{
			public DateTime Date { get; set; }
			public List<PurchaseItemReportDto> Items { get; set; } = new();
		}

		public class PurchaseItemReportDto
		{
			public Guid ProductId { get; set; }
			public string ProductName { get; set; } = "";
			public double Quantity { get; set; }         // отображаемое количество (шт/кг/г)
			public string QuantityUnit { get; set; } = "";
			public double AmountInBase { get; set; }    // г или мл
			public double? Kcal { get; set; }
			public double? Protein { get; set; }
			public double? Fat { get; set; }
			public double? Carb { get; set; }
		}
	}
}
