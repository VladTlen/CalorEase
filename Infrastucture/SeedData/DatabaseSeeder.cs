using Domain.Entities;
using Infrastucture.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastucture.SeedData;

public class DatabaseSeeder
{
	public static async Task SeedAsync(CalorEaseDbContext context, ILogger logger, CancellationToken ct = default)
	{
		if (await context.Products.AnyAsync(ct))
		{
			logger.LogInformation("База уже заполнена, сидер пропущен");
			return;
		}

		logger.LogInformation("🚀 Запуск заполнения базы данных...");

		await SeedNutrients(context, logger);

		await SeedProducts(context, logger);

		logger.LogInformation("✅ Заполнение базы данных завершено.");
	}

	private static async Task SeedNutrients(CalorEaseDbContext context, ILogger logger)
	{
		var nutrients = NutrientSeedData.Nutrients();
		int added = 0, updated = 0;

		foreach (var nutrient in nutrients)
		{
			var existing = await context.Nutrients.FirstOrDefaultAsync(n => n.Id == nutrient.Id);
			if (existing == null)
			{
				context.Nutrients.Add(nutrient);
				added++;
			}
			else
			{
				existing.Unit = nutrient.Unit;
				existing.Name = nutrient.Name;
				existing.Description = nutrient.Description;
				existing.IsActive = nutrient.IsActive;
				updated++;
			}
		}
		await context.SaveChangesAsync();
		logger.LogInformation("🧪 Нутриенты: добавлено {Added}, обновлено {Updated}.", added, updated);
	}

	private static async Task SeedProducts(CalorEaseDbContext context, ILogger logger)
	{
		var nutrients = await context.Nutrients
			.AsNoTracking()
			.ToDictionaryAsync(x => x.Name, StringComparer.OrdinalIgnoreCase);
		int added = 0, updated = 0;

		var products = ProductSeedData.Products(nutrients);
		foreach (var product in products)
		{
			var existing = await context.Products
				.Include(p => p.ProductNutrients)
				.FirstOrDefaultAsync(p => p.Id == product.Id);
			if (existing == null)
			{
				try
				{
					context.Products.Add(product);
					added++;
				}
				catch (Exception ex)
				{
					logger.LogError(ex, "Ошибка при добавлении продукта {ProductId}:{DisplayName}", product.Id, product.DisplayName);
				}
			}
			else
			{
				existing.DisplayName = product.DisplayName;
				existing.NameAliases = product.NameAliases;
				existing.IsIgnored = product.IsIgnored;
				existing.Kcal = product.Kcal;
				existing.Protein = product.Protein;
				existing.Fat = product.Fat;
				existing.Carb = product.Carb;
				existing.UnitSize = product.UnitSize;
				existing.DefaultUnit = product.DefaultUnit;
				existing.ShelfLifeDays = product.ShelfLifeDays;
				existing.UpdatedAt = product.UpdatedAt;
				existing.IsActive = product.IsActive;
				existing.ProductNutrients = product.ProductNutrients
					.Select(pn => new ProductNutrientEntity
					{
						NutrientId = pn.NutrientId,
						AmountPerBase = pn.AmountPerBase,
						BaseUnit = pn.BaseUnit
					}).ToList();

				updated++;
			}
		}
		await context.SaveChangesAsync();
		logger.LogInformation("📦 Продукты: добавлено {Added}, обновлено {Updated}.", added, updated);
	}
}
