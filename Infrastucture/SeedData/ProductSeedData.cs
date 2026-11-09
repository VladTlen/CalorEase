using Domain.Entities;
using Domain.Enums;
using Infrastucture.Helpers;

namespace Infrastucture.SeedData;

public static class ProductSeedData
{
	public static ProductEntity[] Products(Dictionary<string, NutrientEntity> nutrients)
	{
		ProductEntity[] products =
		[

#region Молочные продукты (Dairy)

			new ProductEntity
			{
				NameAliases = new List<string> { "БЗМЖ PARM.Молоко безл.у/паст.1л" },
				DisplayName = "БЗМЖ PARM.Молоко безл.у/паст.1л",
				Kcal = 47,
				Protein = 3,
				Fat = 1.8,
				Carb = 4.7,
				UnitSize = 1000,
				DefaultUnit = UnitSizeType.Milliliter,
				ShelfLifeDays = 7,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 120 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 95 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B2"].Id, AmountPerBase = 0.18 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 0.4 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин A"].Id, AmountPerBase = 40 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 150 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "БЗМЖ ПРОСТ.Мол.б/л у/п1,5%970мл" },
				DisplayName = "БЗМЖ ПРОСТ.Мол.б/л у/п1,5%970мл",
				Kcal = 44,
				Protein = 3,
				Fat = 1.5,
				Carb = 4.7,
				UnitSize = 970,
				DefaultUnit = UnitSizeType.Milliliter,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "БР-ЛИТ.Сыр ЛЕГКИЙ 35% 200г" },
				DisplayName = "БР-ЛИТ.Сыр ЛЕГКИЙ 35% 200г",
				Kcal = 288.6,
				Protein = 31.2,
				Fat = 18.2,
				Carb = 0,
				UnitSize = 200,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 700 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 500 },
					new ProductNutrientEntity { NutrientId = nutrients["Натрий (Na)"].Id, AmountPerBase = 650 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин A"].Id, AmountPerBase = 300 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 1.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 3.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 28 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "БЗМЖ CH.GAL.Сыр ПАРМ.терт.100г" },
				DisplayName = "БЗМЖ CH.GAL.Сыр ПАРМ.терт.100г",
				Kcal = 347,
				Protein = 36.3,
				Fat = 22.4,
				Carb = 0,
				UnitSize = 100,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 700 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 500 },
					new ProductNutrientEntity { NutrientId = nutrients["Натрий (Na)"].Id, AmountPerBase = 650 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин A"].Id, AmountPerBase = 300 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 1.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 3.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 28 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Д.ИЗ.ТАЛ.Творог нап.Абр.4% 130г" },
				DisplayName = "Д.ИЗ.ТАЛ.Творог нап.Абр.4% 130г",
				UnitSize = 130,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 14,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 110 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 140 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B2"].Id, AmountPerBase = 0.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 0.9 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 23 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Д.ИЗ.ТАЛ.Творог нап.Мал.4% 130г" },
				DisplayName = "Д.ИЗ.ТАЛ.Творог нап.Мал.4% 130г",
				UnitSize = 130,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 14,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 110 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 140 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B2"].Id, AmountPerBase = 0.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 0.9 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 23 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ИРБИТ.Молоко паст.3,2% 900мл" },
				DisplayName = "ИРБИТ.Молоко паст.3,2% 900мл",
				Kcal = 90,
				Protein = 3,
				Fat = 3.2,
				Carb = 4.7,
				UnitSize = 900,
				DefaultUnit = UnitSizeType.Milliliter,
				ShelfLifeDays = 7,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 120 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 95 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B2"].Id, AmountPerBase = 0.18 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 0.4 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин A"].Id, AmountPerBase = 40 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 150 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ИРБ.Масло КРЕСТ.сл.в/с72,5%180г", "Масло КРЕСТ.слив.72,5% фол.180г" },
				DisplayName = "Масло КРЕСТ.сл.в/с72,5%180г",
				Kcal = 662,
				Protein = 1,
				Fat = 72.5,
				Carb = 1.4,
				UnitSize = 180,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 365,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин E"].Id, AmountPerBase = 30 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин K"].Id, AmountPerBase = 60 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Йог.ДЕР.ИЗ ТАЛ.абрик.8% 130г" },
				DisplayName = "Йог.ДЕР.ИЗ ТАЛ.абрик.8% 130г",
				UnitSize = 130,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 14,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 110 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 140 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B2"].Id, AmountPerBase = 0.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 0.9 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 23 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Йог.ДЕР.ИЗ ТАЛ.ч/смор.8% 130г" },
				DisplayName = "Йог.ДЕР.ИЗ ТАЛ.ч/смор.8% 130г",
				UnitSize = 130,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 14,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 110 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 140 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B2"].Id, AmountPerBase = 0.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 0.9 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 23 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Йогурт Teos греческий 2%" },
				DisplayName = "Йогурт Teos греческий 2%",
				Kcal = 66.8,
				Protein = 8,
				Fat = 2,
				Carb = 4.2,
				UnitSize = 250,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 14,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 110 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 140 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B2"].Id, AmountPerBase = 0.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 0.9 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 23 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Кефир маложирный 2,5% 500г" },
				DisplayName = "Кефир маложирный 2,5% 500г",
				Kcal = 51,
				Protein = 3,
				Fat = 2.5,
				Carb = 4,
				UnitSize = 500,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 14,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 110 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 140 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B2"].Id, AmountPerBase = 0.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 0.9 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 23 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "LIEB.Сыр ЧИЗБУРГЕР пл.45% 130г" },
				DisplayName = "LIEB.Сыр ЧИЗБУРГЕР пл.45% 130г",
				Kcal = 250,
				Protein = 8,
				Fat = 20,
				Carb = 9,
				UnitSize = 130,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 700 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 500 },
					new ProductNutrientEntity { NutrientId = nutrients["Натрий (Na)"].Id, AmountPerBase = 650 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин A"].Id, AmountPerBase = 300 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 1.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 3.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 28 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Молоко Станция Молочная пастеризованное 2.5% БЗМЖ" },
				DisplayName = "Молоко Станция Молочная пастеризованное 2.5% БЗМЖ",
				Kcal = 55,
				Protein = 3,
				Fat = 2.5,
				Carb = 4.7,
				UnitSize = 930,
				DefaultUnit = UnitSizeType.Milliliter,
				ShelfLifeDays = 7
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ПЕРШ.Кефир 3,2% Пюр-Пак 500г" },
				DisplayName = "ПЕРШ.Кефир 3,2% Пюр-Пак 500г",
				Kcal = 57,
				Protein = 3,
				Fat = 3.2,
				Carb = 4,
				UnitSize = 500,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 14,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 110 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 140 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B2"].Id, AmountPerBase = 0.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 0.9 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 23 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ПЕРШ.Творог 5% 380г" },
				DisplayName = "ПЕРШ.Творог 5% 380г",
				Kcal = 121,
				Protein = 16,
				Fat = 5,
				Carb = 3,
				UnitSize = 380,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 14,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 110 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 140 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B2"].Id, AmountPerBase = 0.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 0.9 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 23 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ПОЛЯНКА Сливки пит.паст.10%0,5л" },
				DisplayName = "ПОЛЯНКА Сливки пит.паст.10%0,5л",
				Kcal = 118,
				Protein = 2.6,
				Fat = 10,
				Carb = 4.5,
				UnitSize = 500,
				DefaultUnit = UnitSizeType.Milliliter,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ПРОСТ.Йогурт ГУСТОЙ ГРЕЧ.235г" },
				DisplayName = "ПРОСТ.Йогурт ГУСТОЙ ГРЕЧ.235г",
				Kcal = 63,
				Protein = 8.7,
				Fat = 2,
				Carb = 2.5,
				UnitSize = 235,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 14,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 110 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 140 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B2"].Id, AmountPerBase = 0.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 0.9 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 23 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "САВ.Йог.ГРЕЧЕСКИЙ TEOS 2% 250г" },
				DisplayName = "САВ.Йог.ГРЕЧЕСКИЙ TEOS 2% 250г",
				Kcal = 66.8,
				Protein = 8,
				Fat = 2,
				Carb = 4.2,
				UnitSize = 250,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 14,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 110 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 140 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B2"].Id, AmountPerBase = 0.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 0.9 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 23 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "СЕЛО ЗЕЛ.Мол.паст.3,2% 930г" },
				DisplayName = "СЕЛО ЗЕЛ.Мол.паст.3,2% 930г",
				Kcal = 60,
				Protein = 3,
				Fat = 3.2,
				Carb = 4.7,
				UnitSize = 930,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Сгущенка вареная Станция Молочная с сахаром 4% БЗМЖ" },
				DisplayName = "Сгущенка вареная Станция Молочная с сахаром 4% БЗМЖ",
				Kcal = 280,
				Protein = 4,
				Fat = 4,
				Carb = 58,
				UnitSize = 370,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "СТ.МОЛ.Мол.ГОСТ цел.сг.сах.360г" },
				DisplayName = "СТ.МОЛ.Мол.ГОСТ цел.сг.сах.360г",
				Kcal = 330,
				Protein = 8.5,
				Fat = 7,
				Carb = 56,
				UnitSize = 360,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 365
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "СТ.МОЛ.Сгущ.ВАРЕН.вар.сах.370г" },
				DisplayName = "СТ.МОЛ.Сгущ.ВАРЕН.вар.сах.370г",
				Kcal = 280,
				Protein = 4,
				Fat = 4,
				Carb = 58,
				UnitSize = 370,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Сыр Liebendorf Чизбургер плавленый 45% БЗМЖ" },
				DisplayName = "Сыр Liebendorf Чизбургер плавленый 45% БЗМЖ",
				Kcal = 250,
				Protein = 8,
				Fat = 20,
				Carb = 9,
				UnitSize = 130,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 700 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 500 },
					new ProductNutrientEntity { NutrientId = nutrients["Натрий (Na)"].Id, AmountPerBase = 650 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин A"].Id, AmountPerBase = 300 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 1.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 3.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 28 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Сыр плавленый Hochland чизбургер ломтики 45% БЗМЖ" },
				DisplayName = "Сыр плавленый Hochland чизбургер ломтики 45% БЗМЖ",
				Kcal = 283,
				Protein = 14.6,
				Fat = 23.3,
				Carb = 4.3,
				UnitSize = 130,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 700 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 500 },
					new ProductNutrientEntity { NutrientId = nutrients["Натрий (Na)"].Id, AmountPerBase = 650 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин A"].Id, AmountPerBase = 300 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 1.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 3.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 28 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "СЫРОБ.Сыр с ветч.пл.45% 130г" },
				DisplayName = "СЫРОБ.Сыр с ветч.пл.45% 130г",
				Kcal = 265,
				Protein = 9.2,
				Fat = 20.6,
				Carb = 10.7,
				UnitSize = 130,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 700 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 500 },
					new ProductNutrientEntity { NutrientId = nutrients["Натрий (Na)"].Id, AmountPerBase = 650 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин A"].Id, AmountPerBase = 300 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 1.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 3.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 28 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Творог Станция Молочная 5% БЗМЖ" },
				DisplayName = "Творог Станция Молочная 5% БЗМЖ",
				Kcal = 120,
				Protein = 16,
				Fat = 5,
				Carb = 3,
				UnitSize = 300,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 14,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 110 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 140 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B2"].Id, AmountPerBase = 0.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 0.9 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 23 }
				]
			},

#endregion Молочные продукты (Dairy)

#region Мясо и птица (Meat & Poultry)

			new ProductEntity
			{
				NameAliases = new List<string> { "АТЯШ.Паштет ПЕЧЕНОЧНЫЙ 95г" },
				DisplayName = "АТЯШ.Паштет ПЕЧЕНОЧНЫЙ 95г",
				Kcal = 322,
				Protein = 7,
				Fat = 30,
				Carb = 6,
				UnitSize = 95,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "АТЯШ.Фарш из свинины/говяд.400г" },
				DisplayName = "АТЯШ.Фарш из свинины/говяд.400г",
				Kcal = 318,
				Protein = 12,
				Fat = 30,
				Carb = 0,
				UnitSize = 400,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ВЕЛИКОС.Пельмени ЛЕГЕНДАРН.800г" },
				DisplayName = "ВЕЛИКОС.Пельмени ЛЕГЕНДАРН.800г",
				Kcal = 240,
				Protein = 10,
				Fat = 11,
				Carb = 26,
				UnitSize = 800,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 180
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ВЕЛИКОС.Хинкали КАВКАЗСКИЕ 800г", "Хинкали Великосочные Кавказские категории В замороженные" },
				DisplayName = "Хинкали Великосочные Кавказские категории В замороженные",
				Kcal = 230,
				Protein = 9,
				Fat = 11,
				Carb = 26,
				UnitSize = 800,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "VLADB.Пельмени мрам.говяд.800г" },
				DisplayName = "VLADB.Пельмени мрам.говяд.800г",
				Kcal = 213,
				Protein = 10,
				Fat = 9,
				Carb = 23,
				UnitSize = 800,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ВЯЗ.Колб.ФИЛЕЙС.КЛАСС.вар.450г" },
				DisplayName = "ВЯЗ.Колб.ФИЛЕЙС.КЛАСС.вар.450г",
				Kcal = 160,
				Protein = 11,
				Fat = 13,
				Carb = 0,
				UnitSize = 450,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Колбаса Рефтинская ПФ Филейная вареная" },
				DisplayName = "Колбаса Рефтинская ПФ Филейная вареная",
				Kcal = 160,
				Protein = 12,
				Fat = 12,
				Carb = 2,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Пельмени Vladbeef Из мраморной говядины" },
				DisplayName = "Пельмени Vladbeef Из мраморной говядины",
				Kcal = 213,
				Protein = 10,
				Fat = 9,
				Carb = 23,
				UnitSize = 800,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "РУЗКОМ Пашт.печ.со сл.мас.117г" },
				DisplayName = "РУЗКОМ Пашт.печ.со сл.мас.117г",
				Kcal = 297,
				Protein = 9,
				Fat = 29,
				Carb = 0,
				UnitSize = 117,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "СЕЛО ЗЕЛ.Мясо бед.ЦБ б/к 1кг" },
				DisplayName = "Мясо бедра цыплёнка Село Зеленое бескостное",
				Kcal = 209.3,
				Protein = 17,
				Fat = 15.7,
				Carb = 0,
				ShelfLifeDays = 7
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ТЕНД.Филе куриное охл.1кг" },
				DisplayName = "Филе куриное охлажденное",
				Kcal = 120,
				Protein = 21,
				Fat = 4,
				Carb = 0,
				ShelfLifeDays = 8
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Филе куриное охлажденное (Куриное царство)" },
				DisplayName = "Филе куриное охлажденное (Куриное царство)",
				Kcal = 120,
				Protein = 21,
				Fat = 4,
				Carb = 0,
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ЧЕРКАШ.Кор.ПРЕМ.б/к св.к/в 320г" },
				DisplayName = "ЧЕРКАШ.Кор.ПРЕМ.б/к св.к/в 320г",
				Kcal = 220,
				Protein = 10,
				Fat = 20,
				Carb = 0,
				UnitSize = 320,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 3
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ЧЕРК.Корейка ПО-ЧЕР.св.в/к 1кг" },
				DisplayName = "ЧЕРК.Корейка ПО-ЧЕР.св.в/к 1кг",
				Kcal = 110,
				Protein = 17,
				Fat = 2.5,
				Carb = 4,
				ShelfLifeDays = 3
			},

#endregion Мясо и птица (Meat & Poultry)

#region Рыба и морепродукты (Fish & Seafood)

			new ProductEntity
			{
				NameAliases = new List<string> { "F.H.Килька балт.об.т/с ж/б 240г" },
				DisplayName = "F.H.Килька балт.об.т/с ж/б 240г",
				UnitSize = 240,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 365,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин D"].Id, AmountPerBase = 8 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 4 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 220 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 36 },
					new ProductNutrientEntity { NutrientId = nutrients["Йод (I)"].Id, AmountPerBase = 30 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "F.H.Тунец рубл. филе в с/с 185г" },
				DisplayName = "F.H.Тунец рубл. филе в с/с 185г",
				Kcal = 133,
				Protein = 24,
				Fat = 0.35,
				Carb = 0,
				UnitSize = 185,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 365,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин D"].Id, AmountPerBase = 8 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 4 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 220 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 36 },
					new ProductNutrientEntity { NutrientId = nutrients["Йод (I)"].Id, AmountPerBase = 30 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "FISH H.Тунец кус.в с/с ж/б 185г" },
				DisplayName = "FISH H.Тунец кус.в с/с ж/б 185г",
				Kcal = 73.1,
				Protein = 16.3,
				Fat = 0.8,
				Carb = 0,
				UnitSize = 185,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 365,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин D"].Id, AmountPerBase = 8 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 4 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 220 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 36 },
					new ProductNutrientEntity { NutrientId = nutrients["Йод (I)"].Id, AmountPerBase = 30 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "F.H.Скумбрия нат.доб.мас.240г", "Скумбрия Fish House атлантическая натуральная с добавлением масла" },
				DisplayName = "Скумбрия Fish House",
				Kcal = 150,
				Protein = 20,
				Fat = 7.5,
				Carb = 0,
				UnitSize = 240,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 365,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин D"].Id, AmountPerBase = 8 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 4 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 220 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 36 },
					new ProductNutrientEntity { NutrientId = nutrients["Йод (I)"].Id, AmountPerBase = 30 }
				]
			},

#endregion Рыба и морепродукты (Fish & Seafood)

#region Хлеб и выпечка (Bakery)
			new ProductEntity
			{
				NameAliases = new List<string> { "АКУЛ.Изд.х/б МЯФЛИ 310г" },
				DisplayName = "АКУЛ.Изд.х/б МЯФЛИ 310г",
				Kcal = 470,
				Protein = 6.1,
				Fat = 27.9,
				Carb = 48.5,
				UnitSize = 310,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Багет ржаной чесночный 180г" },
				DisplayName = "Багет ржаной чесночный 180г",
				Kcal = 332,
				Protein = 6.5,
				Fat = 14,
				Carb = 45.1,
				UnitSize = 180,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Багет чесночный 158г" },
				DisplayName = "Багет чесночный 158г",
				Kcal = 305.8,
				Protein = 6.7,
				Fat = 11,
				Carb = 45,
				UnitSize = 158,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Батон Реж-Хлеб Подмосковный нарезка" },
				DisplayName = "Батон Реж-Хлеб Подмосковный нарезка",
				Kcal = 256,
				Protein = 7.5,
				Fat = 2.6,
				Carb = 50.6,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "MAK.Изд.м.СП.вер.д.гр.А в/с450г" },
				DisplayName = "MAK.Изд.м.СП.вер.д.гр.А в/с450г",
				UnitSize = 450,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "MIS.Лепешк.ТОРТИЛ.пш.ор.250г" },
				DisplayName = "MIS.Лепешк.ТОРТИЛ.пш.ор.250г",
				Kcal = 280,
				Protein = 7,
				Fat = 7,
				Carb = 46,
				UnitSize = 250,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 180
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "МХИТАРЯН Лавашики 220г" },
				DisplayName = "МХИТАРЯН Лавашики 220г",
				Kcal = 229,
				Protein = 7.6,
				Fat = 0.7,
				Carb = 51,
				UnitSize = 220,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 5
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "П.КАФЕ Улит.ГР.нач.кур.кар.130г" },
				DisplayName = "П.КАФЕ Улит.ГР.нач.кур.кар.130г",
				Kcal = 230,
				Protein = 9,
				Fat = 7,
				Carb = 33,
				UnitSize = 130,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "П.КАФЕ Ул.КОС.СЫР/КАР/Б.гр.130г" },
				DisplayName = "П.КАФЕ Ул.КОС.СЫР/КАР/Б.гр.130г",
				Kcal = 230,
				Protein = 9,
				Fat = 7,
				Carb = 33,
				UnitSize = 130,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "РЕЖ-ХЛ.Хлеб БОРОДИНСКИЙ 600г" },
				DisplayName = "РЕЖ-ХЛ.Хлеб БОРОДИНСКИЙ 600г",
				Kcal = 220,
				Protein = 7,
				Fat = 1,
				Carb = 46,
				UnitSize = 600,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 360,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B1"].Id, AmountPerBase = 0.17 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 1.6 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.12 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 200 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 150 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 40 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 3 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Натрий (Na)"].Id, AmountPerBase = 500 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Улитка Косичка С Сыром/Картофелем/Беконом греческая" },
				DisplayName = "Улитка Косичка С Сыром/Картофелем/Беконом греческая",
				Kcal = 230,
				Protein = 9,
				Fat = 7.5,
				Carb = 31.5,
				UnitSize = 130,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 1
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "П.КАФЕ Чебурек с мясом 85г" },
				DisplayName = "Чебурек с мясом(Пятерочка)",
				Kcal = 253,
				Protein = 11.7,
				Fat = 12.7,
				Carb = 24.4,
				UnitSize = 85,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 1
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Снек с картоф/сыром/зелен.70г" },
				DisplayName = "Снек с картоф/сыром/зелен(Пятерочка)",
				Kcal = 308,
				Protein = 5,
				Fat = 17,
				Carb = 31,
				UnitSize = 70,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 1
			},

#endregion Хлеб и выпечка (Bakery)

#region Макароны и крупы (Pasta & Grains)

			new ProductEntity
			{
				NameAliases = new List<string> { "Макароны Makfa Спагетти" },
				DisplayName = "Макароны Makfa Спагетти",
				Kcal = 342,
				Protein = 12,
				Fat = 1.3,
				Carb = 70.5,
				UnitSize = 400,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 365,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.1 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 45 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 120 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B1"].Id, AmountPerBase = 0.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 2.1 },
					new ProductNutrientEntity { NutrientId = nutrients["Марганец (Mn)"].Id, AmountPerBase = 0.8 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "MAKFA Макар.перья 450г" },
				DisplayName = "MAKFA Макар.перья 450г",
				Kcal = 342,
				Protein = 12,
				Fat = 1.3,
				Carb = 70.5,
				UnitSize = 450,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 365,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.1 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 45 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 120 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B1"].Id, AmountPerBase = 0.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 2.1 },
					new ProductNutrientEntity { NutrientId = nutrients["Марганец (Mn)"].Id, AmountPerBase = 0.8 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ШЕБЕК.Макар.РОЖОК п/буб202 450г" },
				DisplayName = "Макароны Шебекинские рожок полубублик",
				Kcal = 350,
				Protein = 13,
				Fat = 1.5,
				Carb = 72,
				UnitSize = 450,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 730
			},

#endregion Макароны и крупы (Pasta & Grains)

#region Консервы и заготовки (Canned & Pickled)

			new ProductEntity
			{
				NameAliases = new List<string> { "GL.VIL.Баклажаны обж.с овощ350г" },
				DisplayName = "GL.VIL.Баклажаны обж.с овощ350г",
				Kcal = 50,
				Protein = 1,
				Fat = 2,
				Carb = 6.5,
				UnitSize = 350,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "GL.VIL.Капуста кваш.с морк.700г" },
				DisplayName = "GL.VIL.Капуста кваш.с морк.700г",
				Kcal = 19,
				Protein = 1.9,
				Fat = 0,
				Carb = 2.2,
				UnitSize = 700,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "GL.VIL.Огурцы мар.целые 680г" },
				DisplayName = "GL.VIL.Огурцы мар.целые 680г",
				Kcal = 12,
				Protein = 0,
				Fat = 0,
				Carb = 3,
				UnitSize = 680,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "GL.VIL.Том.ЧЕРРИ тепл.кр.250г" },
				DisplayName = "GL.VIL.Том.ЧЕРРИ тепл.кр.250г",
				Kcal = 15,
				Protein = 0.8,
				Fat = 0.1,
				Carb = 2.8,
				UnitSize = 250,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},

#endregion Консервы и заготовки (Canned & Pickled)

#region Напитки (Beverages)

			new ProductEntity
			{
				NameAliases = new List<string> { "Айс латте стакан 400" },
				DisplayName = "Айс латте стакан 400",
				Kcal = 41,
				Protein = 2,
				Fat = 2.1,
				Carb = 3.1,
				UnitSize = 400,
				DefaultUnit = UnitSizeType.Milliliter,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Апельсиновый сок свежевыжатый 0,5л (касса)" },
				DisplayName = "Апельсиновый сок свежевыжатый 0,5л (касса)",
				Kcal = 108,
				Protein = 3,
				Fat = 1,
				Carb = 24,
				UnitSize = 500,
				DefaultUnit = UnitSizeType.Milliliter,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ASSAND Чай зел.мелис.пак25х1,5г" },
				DisplayName = "ASSAND Чай зел.мелис.пак25х1,5г",
				IsActive = false
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "БОЧК.Вода АЛТ.АКВА н/г ПЭТ 1.3л" },
				DisplayName = "БОЧК.Вода АЛТ.АКВА н/г ПЭТ 1.3л",
				Kcal = 0,
				Protein = 0,
				Fat = 0,
				Carb = 0,
				UnitSize = 1300,
				DefaultUnit = UnitSizeType.Milliliter,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ВК/ПОЛ.Шиповник нат.пор.75г" },
				DisplayName = "ВК/ПОЛ.Шиповник нат.пор.75г",
				Kcal = 259,
				Protein = 4.5,
				Fat = 0,
				Carb = 60.1,
				UnitSize = 75,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Вода ОБУХОВСКАЯ 1 мин.газ.0,5л" },
				DisplayName = "Вода ОБУХОВСКАЯ 1 мин.газ.0,5л",
				Kcal = 0,
				Protein = 0,
				Fat = 0,
				Carb = 0,
				UnitSize = 500,
				DefaultUnit = UnitSizeType.Milliliter,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Вода СВЯТОЙ ИСТОЧНИК б/г 0,33л" },
				DisplayName = "Вода СВЯТОЙ ИСТОЧНИК б/г 0,33л",
				Kcal = 0,
				Protein = 0,
				Fat = 0,
				Carb = 0,
				UnitSize = 330,
				DefaultUnit = UnitSizeType.Milliliter,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Вода СВЯТОЙ ИСТОЧНИК б/г 0,5л" },
				DisplayName = "Вода СВЯТОЙ ИСТОЧНИК б/г 0,5л",
				Kcal = 0,
				Protein = 0,
				Fat = 0,
				Carb = 0,
				UnitSize = 500,
				DefaultUnit = UnitSizeType.Milliliter,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "GREENF.Чай GREEN MEL.зел25х1,5г" },
				DisplayName = "GREENF.Чай GREEN MEL.зел25х1,5г",
				IsActive = false
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ЕССЕН.Вода №17 мин.газ.0,45л" },
				DisplayName = "ЕССЕН.Вода №17 мин.газ.0,45л",
				Kcal = 0,
				Protein = 0,
				Fat = 0,
				Carb = 0,
				UnitSize = 450,
				DefaultUnit = UnitSizeType.Milliliter,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ЕССЕН.Вода №4 мин.газ.0,45л" },
				DisplayName = "ЕССЕН.Вода №4 мин.газ.0,45л",
				Kcal = 0,
				Protein = 0,
				Fat = 0,
				Carb = 0,
				UnitSize = 450,
				DefaultUnit = UnitSizeType.Milliliter,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ЖАРДИН Кофе АРАБ.ОРО н.р.с.85г", "Кофе Jardin Colombia95г уп.15шт" },
				DisplayName = "ЖАРДИН Кофе АРАБ.ОРО н.р.с.85г",
				Kcal = 92,
				Protein = 15,
				Fat = 3,
				Carb = 0,
				UnitSize = 85,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 720
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Имбирный эль БЬЮТИ Ананас+Куркума+Мака" },
				DisplayName = "Имбирный эль БЬЮТИ Ананас+Куркума+Мака",
				Kcal = 50,
				Protein = 0.5,
				Fat = 0.3,
				Carb = 11,
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Имбирный эль ФИТНЕС Лайм+Женьшень+Мака" },
				DisplayName = "Имбирный эль ФИТНЕС Лайм+Женьшень+Мака",
				Kcal = 30,
				Protein = 0.5,
				Fat = 0.4,
				Carb = 6,
				ShelfLifeDays = 365,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.1 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 45 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 120 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B1"].Id, AmountPerBase = 0.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 2.1 },
					new ProductNutrientEntity { NutrientId = nutrients["Марганец (Mn)"].Id, AmountPerBase = 0.8 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Имбирный эль ЭНЕРДЖИ Гранат+Лимонник+Гуарана" },
				DisplayName = "Имбирный эль ЭНЕРДЖИ Гранат+Лимонник+Гуарана",
				Kcal = 45,
				Protein = 0.5,
				Fat = 0.3,
				Carb = 10,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Какао ЗОЛОТ.ЯРЛЫК порошок 100г" },
				DisplayName = "Какао ЗОЛОТ.ЯРЛЫК порошок 100г",
				Kcal = 350,
				Protein = 24,
				Fat = 15,
				Carb = 10,
				UnitSize = 100,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 360,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B2"].Id, AmountPerBase = 0.24 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 1.9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.12 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 1524 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 734 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 499 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 13.9 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 6.8 },
					new ProductNutrientEntity { NutrientId = nutrients["Марганец (Mn)"].Id, AmountPerBase = 3.8 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "КАМЫШЛОВ.Квас ХЛЕБНЫЙ н/ф" },
				DisplayName = "КАМЫШЛОВ.Квас ХЛЕБНЫЙ н/ф",
				Kcal = 21,
				Protein = 0.8,
				Fat = 0,
				Carb = 4.4,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Капучино" },
				DisplayName = "Капучино",
				Kcal = 40.67,
				Protein = 2.01,
				Fat = 2.17,
				Carb = 3.13,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Комбуча Лаванда и ваниль" },
				DisplayName = "Комбуча Лаванда и ваниль",
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "К.Ц.Вода негаз. 5л" },
				DisplayName = "К.Ц.Вода негаз. 5л",
				Kcal = 0,
				Protein = 0,
				Fat = 0,
				Carb = 0,
				UnitSize = 5000,
				DefaultUnit = UnitSizeType.Milliliter,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Латте" },
				DisplayName = "Латте",
				Kcal = 41,
				Protein = 2.02,
				Fat = 2.17,
				Carb = 3.17,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Лимонад Маракуйя-Малина" },
				DisplayName = "Лимонад Маракуйя-Малина",
				Kcal = 34,
				Protein = 1,
				Fat = 1,
				Carb = 5,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Лимонад Пикантная груша" },
				DisplayName = "Лимонад Пикантная груша",
				Kcal = 39,
				Protein = 0,
				Fat = 0,
				Carb = 9,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Лимонад Чёрная смородина и Пало санто" },
				DisplayName = "Лимонад Чёрная смородина и Пало санто",
				Kcal = 46,
				Protein = 0.05,
				Fat = 0,
				Carb = 6,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Матча латте" },
				DisplayName = "Матча латте",
				Kcal = 46,
				Protein = 0.05,
				Fat = 0,
				Carb = 6,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "НОВОКУР.Вода КЛАССИКА 5л" },
				DisplayName = "НОВОКУР.Вода КЛАССИКА 5л",
				Kcal = 0,
				Protein = 0,
				Fat = 0,
				Carb = 0,
				UnitSize = 5000,
				DefaultUnit = UnitSizeType.Milliliter,
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Пиво ЖИГУЛ.ФИРМ.б/алк.ж/б 0.45л" },
				DisplayName = "Пиво ЖИГУЛ.ФИРМ.б/алк.ж/б 0.45л",
				Kcal = 20,
				Protein = 0,
				Fat = 0,
				Carb = 3.5,
				UnitSize = 450,
				DefaultUnit = UnitSizeType.Milliliter,
				ShelfLifeDays = 180,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 0.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.1 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 6 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 30 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Пиво СТ.АРТУА Б/АЛК.ж/б 0.33л" },
				DisplayName = "Пиво СТ.АРТУА Б/АЛК.ж/б 0.33л",
				UnitSize = 330,
				Kcal = 18,
				Protein = 0.3,
				Fat = 0,
				Carb = 4.2,
				DefaultUnit = UnitSizeType.Milliliter,
				ShelfLifeDays = 180,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 0.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.1 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 6 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 30 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Нап.пив.BUD св.б/алк.ж/б 0.45л" },
				DisplayName = "Нап.пив.BUD св.б/алк.ж/б 0.45л",
				UnitSize = 450,
				Kcal = 31,
				Protein = 0.4,
				Fat = 0,
				Carb = 6,
				DefaultUnit = UnitSizeType.Milliliter,
				ShelfLifeDays = 180,
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Газировка Орех кола" },
				DisplayName = "Газировка Орех кола",
				Kcal = 22,
				Protein = 0,
				Fat = 0,
				Carb = 5.5,
				ShelfLifeDays = 30
			},

#endregion Напитки (Beverages)

#region Соусы и специи (Sauces & Spices)

			new ProductEntity
			{
				NameAliases = new List<string> { "АЙДИГО Лист лавровый 15г" },
				DisplayName = "АЙДИГО Лист лавровый 15г",
				Kcal = 300,
				Protein = 7.5,
				Fat = 8.5,
				Carb = 49,
				UnitSize = 15,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Васаби 5гр (прямоугольник) от поставщика" },
				DisplayName = "Васаби 5гр (прямоугольник) от поставщика",
				Kcal = 8,
				Protein = 0,
				Fat = 0,
				Carb = 2,
				UnitSize = 5,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "KOTANYI Корица молотая,пак 25г" },
				DisplayName = "KOTANYI Корица молотая,пак 25г",
				Kcal = 247,
				Protein = 4,
				Fat = 1,
				Carb = 81,
				UnitSize = 25,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "KOTANYI Лук репчатый суш.20г" },
				DisplayName = "KOTANYI Лук репчатый суш.20г",
				Kcal = 347,
				Protein = 13,
				Fat = 2,
				Carb = 61,
				UnitSize = 20,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "KOTANYI Перец черный мол,пак20г" },
				DisplayName = "KOTANYI Перец черный мол,пак20г",
				Kcal = 306,
				Protein = 11,
				Fat = 1.5,
				Carb = 53,
				UnitSize = 20,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "KOTANYI Чеснок изм.пак 28г" },
				DisplayName = "KOTANYI Чеснок изм.пак 28г",
				Kcal = 319,
				Protein = 18,
				Fat = 0.4,
				Carb = 55,
				UnitSize = 28,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "MAG.Куб.ЗОЛОТ.БУЛЬОН С КУР.72г" },
				DisplayName = "MAG.Куб.ЗОЛОТ.БУЛЬОН С КУР.72г",
				Kcal = 251,
				Protein = 2.3,
				Fat = 7.1,
				Carb = 44,
				UnitSize = 72,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Панировка Yelli Chef BBQ для сочного мяса в панировке с копченой паприкой и кунжутом" },
				DisplayName = "Панировка Yelli Chef BBQ для сочного мяса в панировке с копченой паприкой и кунжутом",
				Kcal = 387,
				Protein = 13,
				Fat = 4.5,
				Carb = 73,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Соус Домшим соевый" },
				DisplayName = "Соус Домшим соевый",
				Kcal = 20,
				Protein = 1,
				Fat = 0,
				Carb = 4.5,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "YEL.CH.Пан.BBQ коп.пап/кун.200г" },
				DisplayName = "YEL.CH.Пан.BBQ коп.пап/кун.200г",
				UnitSize = 200,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},

#endregion Соусы и специи (Sauces & Spices)

#region Сладости и десерты (Sweets & Desserts)

			new ProductEntity
			{
				NameAliases = new List<string> { "Вафли мини \"кокосовые\"" },
				DisplayName = "Вафли мини \"кокосовые\"",
				Kcal = 576.5,
				Protein = 5.8,
				Fat = 37.7,
				Carb = 53.5,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ДЕВ.ОСТР.Пирожное ВАР.биск.180г" },
				DisplayName = "ДЕВ.ОСТР.Пирожное ВАР.биск.180г",
				UnitSize = 180,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Десерт ГРАФСКИЕ РАЗВАЛИНЫ 250г" },
				DisplayName = "Десерт ГРАФСКИЕ РАЗВАЛИНЫ 250г",
				UnitSize = 250,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Десерт Творожный соблазн" },
				DisplayName = "Десерт Творожный соблазн",
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "FANTEL Пирожное СМЕТАННОЕ 150г" },
				DisplayName = "FANTEL Пирожное СМЕТАННОЕ 150г",
				Kcal = 240,
				Protein = 3,
				Fat = 13,
				Carb = 28,
				UnitSize = 150,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Конфета NUTS 66г" },
				DisplayName = "Конфета NUTS 66г",
				Kcal = 479,
				Protein = 4.7,
				Fat = 21,
				Carb = 66,
				UnitSize = 66,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 210
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Меренги яблочные Ягодные" },
				DisplayName = "Меренги яблочные Ягодные",
				Kcal = 360,
				Protein = 7.5,
				Fat = 0,
				Carb = 82,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Моти Фисташка-Малина" },
				DisplayName = "Моти Фисташка-Малина",
				Kcal = 286,
				Protein = 111,
				Fat = 10,
				Carb = 38,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "МАГНАТ Мор.G.КР-ЧИЗ СОЛ.КАР.65г", "Мороженое Магнат Gold Эскимо сливочное Крем-чиз и соленая карамель 8% БЗМЖ" },
				DisplayName = "Мороженое Магнат Gold Эскимо сливочное Крем-чиз и соленая карамель 8% БЗМЖ",
				Kcal = 329,
				Protein = 4.3,
				Fat = 18.5,
				Carb = 35.5,
				UnitSize = 65,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 480
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "МАГНАТ Мор.ШОК.ТР.эс.сл.шок.67г" },
				DisplayName = "Мороженое Магнат Шоколадный трюфель эскимо 8% 67г",
				Kcal = 320,
				Protein = 4,
				Fat = 18.7,
				Carb = 32.5,
				UnitSize = 67,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 480
			},
			new ProductEntity
			{
				NameAliases = new List<string> {"СТ.МОЛ.Мор.ЭСК.ПЛ.ч/смор.15%70г", "Мороженое Станция Молочная Эскимо пломбир с ароматом ванили, черносмородиновым наполнителем в шоколадной глазури 15% БЗМЖ" },
				DisplayName = "Мороженое Станция Молочная Эскимо пломбир с ароматом ванили, черносмородиновым наполнителем в шоколадной глазури 15% БЗМЖ",
				Kcal = 310,
				Protein = 2.5,
				Fat = 22.5,
				Carb = 24.5,
				UnitSize = 70,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 365
			},
			new ProductEntity
			{
				NameAliases = new List<string> {"САРАФ.Мор.ЗЕФ.эск.ван.гл.8% 75г", "мороженого «Сарафаново» Зефир Эскимо" },
				DisplayName = "мороженого «Сарафаново» Зефир Эскимо",
				Kcal = 280,
				Protein = 4,
				Fat = 19,
				Carb = 22,
				UnitSize = 75,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 365
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "СЦ Сахар бел.крис.свек.ТС2 500г" },
				DisplayName = "СЦ Сахар бел.крис.свек.ТС2 500г",
				Kcal = 400,
				Protein = 0,
				Fat = 0,
				Carb = 100,
				UnitSize = 500,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 1460
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Торт медовый" },
				DisplayName = "Торт медовый",
				Kcal = 331,
				Protein = 4.5,
				Fat = 17.2,
				Carb = 39.5,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Торт Наполеон" },
				DisplayName = "Торт Наполеон",
				Kcal = 243,
				Protein = 5.1,
				Fat = 12.3,
				Carb = 28,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Торт Шоколадная долина" },
				DisplayName = "Торт Шоколадная долина",
				Kcal = 313,
				Protein = 5.4,
				Fat = 12,
				Carb = 45.7,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Чизкейк Нью-Йорк" },
				DisplayName = "Чизкейк Нью-Йорк",
				Kcal = 411,
				Protein = 7.3,
				Fat = 26.7,
				Carb = 35.3,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Чизкейк тотальный шоколад" },
				DisplayName = "Чизкейк тотальный шоколад",
				Kcal = 349,
				Protein = 6,
				Fat = 25,
				Carb = 25,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Чизкейк Шоколадный" },
				DisplayName = "Чизкейк Шоколадный",
				Kcal = 313,
				Protein = 10,
				Fat = 18,
				Carb = 29,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Ч.ЛИН.Мор.эс.ван.шок.гл.12% 62г" },
				DisplayName = "Мороженое Чистая линия Эскимо пломбир с ароматом ванили в шоколадной глазури 12% БЗМЖ",
				Kcal = 300,
				Protein = 3.8,
				Fat = 21.9,
				Carb = 22.4,
				UnitSize = 62,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 730
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ВЕЧ.ЕК.Мор.эск.пл.шок.15% 70г" },
				DisplayName = "Эскимо Вечерний Екатеринбург пломбир ванильный в шоколаде 15%, 70г",
				Kcal = 324,
				Protein = 3.6,
				Fat = 24,
				Carb = 23.6,
				UnitSize = 70,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 365
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "МАГНАТ Мор.НЕВ.СЛИВ.эск.шар.62г" },
				DisplayName = "МАГНАТ Даниссимо «Невероятно сливочный»",
				Kcal = 340,
				Protein = 4.4,
				Fat = 20,
				Carb = 34.5,
				UnitSize = 62,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 540
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "СВИТЛ.Пломб.эск.ван.ж/гл.15%80г" },
				DisplayName = "Эскимо Свитлогорье пломбир ванильное в глазури 15%",
				Kcal = 310,
				Protein = 3.1,
				Fat = 24,
				Carb = 20,
				UnitSize = 62,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 730
			},

#endregion Сладости и десерты (Sweets & Desserts)

#region Фрукты и овощи (Fruits & Vegetables)

			new ProductEntity
			{
				NameAliases = new List<string> { "Апельсины" },
				DisplayName = "Апельсины",
				Kcal = 43,
				Protein = 0.9,
				Fat = 0.2,
				Carb = 8.1,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Бананы" },
				DisplayName = "Бананы",
				Kcal = 87,
				Protein = 1.7,
				Fat = 0,
				Carb = 22.1,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Виноград КИШ-МИШ" },
				DisplayName = "Виноград КИШ-МИШ",
				Kcal = 73,
				Protein = 0.5,
				Fat = 0,
				Carb = 17.8,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Грибы ШАМПИНЬОНЫ 1кг" },
				DisplayName = "Грибы ШАМПИНЬОНЫ 1кг",
				Kcal = 27,
				Protein = 4.3,
				Fat = 0.1,
				Carb = 0.1,
				UnitSize = 1000,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Грибы ШАМПИНЬОНЫ 250г" },
				DisplayName = "Грибы ШАМПИНЬОНЫ 250г",
				Kcal = 27,
				Protein = 4.3,
				Fat = 0.1,
				Carb = 0.1,
				UnitSize = 250,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Дск Яблоки Гала" },
				DisplayName = "Дск Яблоки Гала",
				Kcal = 52,
				Protein = 0.3,
				Fat = 0.3,
				Carb = 52,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Зелень Ассорти лук/укр/петр.70г" },
				DisplayName = "Зелень Ассорти лук/укр/петр.70г",
				Kcal = 34,
				Protein = 2.5,
				Fat = 0.3,
				Carb = 5.3,
				UnitSize = 70,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Зелень Лук в упаковке 100г" },
				DisplayName = "Зелень Лук в упаковке 100г",
				Kcal = 20,
				Protein = 1.3,
				Fat = 0.1,
				Carb = 3.2,
				UnitSize = 100,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Зелень Лук зелёный в упаков.50г" },
				DisplayName = "Зелень Лук зелёный в упаков.50г",
				Kcal = 19,
				Protein = 1.3,
				Fat = 0,
				Carb = 4.6,
				UnitSize = 50,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Имбирь 30 гр." },
				DisplayName = "Имбирь 30 гр.",
				Kcal = 15,
				Protein = 0.3,
				Fat = 0,
				Carb = 3.5,
				UnitSize = 30,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Кабачки 1кг" },
				DisplayName = "Кабачки 1кг",
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Картофель отечеств.ранний" },
				DisplayName = "Картофель отечеств.ранний",
				Kcal = 77,
				Protein = 2,
				Fat = 1,
				Carb = 17,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Картофель фасов" },
				DisplayName = "Картофель фасов",
				Kcal = 77,
				Protein = 2,
				Fat = 0.4,
				Carb = 16.3,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Лимоны 1кг" },
				DisplayName = "Лимоны 1кг",
				Kcal = 29,
				Protein = 1.1,
				Fat = 0.3,
				Carb = 9,
				ShelfLifeDays = 30,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B1"].Id, AmountPerBase = 0.04 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.08 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин E"].Id, AmountPerBase = 0.15 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 138 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 16 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 8 },
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 26 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 0.6 },
					new ProductNutrientEntity { NutrientId = nutrients["Натрий (Na)"].Id, AmountPerBase = 2 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Лук репчатый" },
				DisplayName = "Лук репчатый",
				Kcal = 40,
				Protein = 1.1,
				Fat = 0.1,
				Carb = 9.0,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Мандарины" },
				DisplayName = "Мандарины",
				Kcal = 33,
				Protein = 0.8,
				Fat = 0.2,
				Carb = 7.5,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Огурцы среднеплодные" },
				DisplayName = "Огурцы среднеплодные",
				Kcal = 16.5,
				Protein = 0.8,
				Fat = 0.1,
				Carb = 3.4,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Перец красный сладкий" },
				DisplayName = "Перец красный сладкий",
				Kcal = 27,
				Protein = 1.3,
				Fat = 0.1,
				Carb = 5.3,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Салат листовой в горшочке 1шт" },
				DisplayName = "Салат листовой в горшочке",
				Kcal = 15,
				Protein = 1.4,
				Fat = 0.2,
				Carb = 2.9,
				UnitSize = 80,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 14,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин A"].Id, AmountPerBase = 436 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин K"].Id, AmountPerBase = 126.3 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B1"].Id, AmountPerBase = 0.07 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B2"].Id, AmountPerBase = 0.08 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.09 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 194 },
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 36 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 13 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 29 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 0.86 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Томаты" },
				DisplayName = "Томаты",
				Kcal = 24,
				Protein = 0.9,
				Fat = 0.2,
				Carb = 3.9,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Томаты Фламенко сливовидные" },
				DisplayName = "Томаты Фламенко сливовидные",
				Kcal = 18,
				Protein = 0.9,
				Fat = 0.0,
				Carb = 3.9,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Чеснок свежий", "Чеснок фасованный 1уп" },
				DisplayName = "Чеснок(фасованный)",
				Kcal = 29,
				Protein = 6.3,
				Fat = 0.5,
				Carb = 33,
				UnitSize = 100,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 90,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B1"].Id, AmountPerBase = 0.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 0.7 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 1.24 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 401 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 153 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 25 },
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 181 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.7 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.16 },
					new ProductNutrientEntity { NutrientId = nutrients["Марганец (Mn)"].Id, AmountPerBase = 1.67 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 14.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Натрий (Na)"].Id, AmountPerBase = 17 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Яблоки Голден" },
				DisplayName = "Яблоки Голден",
				Kcal = 47,
				Protein = 0.4,
				Fat = 0.4,
				Carb = 9.8,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Яблоки Ред Делишес" },
				DisplayName = "Яблоки Ред Делишес",
				Kcal = 59,
				Protein = 0.27,
				Fat = 0.2,
				Carb = 11.76,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Яблоко сезонное" },
				DisplayName = "Яблоко сезонное",
				Kcal = 47,
				Protein = 0.4,
				Fat = 0.4,
				Carb = 9.8,
				ShelfLifeDays = 30
			},

#endregion Фрукты и овощи (Fruits & Vegetables)

#region Готовые блюда (Ready meals)

			new ProductEntity
			{
				NameAliases = new List<string> { "Бельгийская вафля с курицей в соусе Ранч и свежими овощами" },
				DisplayName = "Бельгийская вафля с курицей в соусе Ранч и свежими овощами",
				Kcal = 147,
				Protein = 4.9,
				Fat = 8.5,
				Carb = 12.8,
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Биточек куриный с фузилли" },
				DisplayName = "Биточек куриный с фузилли",
				Kcal = 168,
				Protein = 8,
				Fat = 5.5,
				Carb = 21,
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Винегрет" },
				DisplayName = "Винегрет",
				Kcal = 90,
				Protein = 1.8,
				Fat = 5.2,
				Carb = 8.9,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Горячий онигири с беконом и черным перцем" },
				DisplayName = "Горячий онигири с беконом и черным перцем",
				Kcal = 257,
				Protein = 7.4,
				Fat = 9.1,
				Carb = 36.3,
				ShelfLifeDays = 2,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B1"].Id, AmountPerBase = 0.15 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 120 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 150 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 20 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Горячий онигири с курицей Чили" },
				DisplayName = "Горячий онигири с курицей Чили",
				Kcal = 156,
				Protein = 6.4,
				Fat = 7,
				Carb = 21.6,
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Горячий онигири чикен карри с сыром чеддер" },
				DisplayName = "Горячий онигири чикен карри с сыром чеддер",
				Kcal = 205,
				Protein = 7.2,
				Fat = 5.6,
				Carb = 31.5,
				ShelfLifeDays = 30,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Кальций (Ca)"].Id, AmountPerBase = 700 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 500 },
					new ProductNutrientEntity { NutrientId = nutrients["Натрий (Na)"].Id, AmountPerBase = 650 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин A"].Id, AmountPerBase = 300 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B12"].Id, AmountPerBase = 1.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 3.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Магний (Mg)"].Id, AmountPerBase = 28 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Горячий тост в яйце с курицей и сыром" },
				DisplayName = "Горячий тост в яйце с курицей и сыром",
				Kcal = 357,
				Protein = 13.2,
				Fat = 28.2,
				Carb = 24.2,
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Гуляшик куриный с рисом" },
				DisplayName = "Гуляшик куриный с рисом",
				Kcal = 76,
				Protein = 5.8,
				Fat = 1.2,
				Carb = 10.6,
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Д. Jame's burger" },
				DisplayName = "Д. Jame's burger",
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Д. Креветки гриль в карри глазури" },
				DisplayName = "Д. Креветки гриль в карри глазури",
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Д. Shrimp burger" },
				DisplayName = "Д. Shrimp burger",
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Д. Shrimp burger vol.2" },
				DisplayName = "Д. Shrimp burger vol.2",
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "DOSH.Лапша ЧАН РАМ.ост.гов.120г" },
				DisplayName = "DOSH.Лапша ЧАН РАМ.ост.гов.120г",
				Kcal = 420,
				Protein = 8.5,
				Fat = 14,
				Carb = 66,
				UnitSize = 120,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ДОШ.Лапша б/пр говяжья 90г" },
				DisplayName = "ДОШ.Лапша б/пр говяжья 90г",
				Kcal = 440,
				Protein = 7,
				Fat = 18,
				Carb = 63,
				UnitSize = 90,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Жульен с курицей и грибами и гречневой кашей" },
				DisplayName = "Жульен с курицей и грибами и гречневой кашей",
				Kcal = 180,
				Protein = 10.1,
				Fat = 8.7,
				Carb = 15.5,
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "JINM.Лапша УД.яп.вк.гов.149г" },
				DisplayName = "JINM.Лапша УД.яп.вк.гов.149г",
				Kcal = 417,
				Protein = 9.1,
				Fat = 15.4,
				Carb = 59.9,
				UnitSize = 149,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Кесадилья с курицей гриль" },
				DisplayName = "Кесадилья с курицей гриль",
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Клаб тост с курицей 0.00" },
				DisplayName = "Клаб тост с курицей 0.00",
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Курица гриль" },
				DisplayName = "Курица гриль",
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "L.ВК.Онигири кур.в с.тер.110г" },
				DisplayName = "L.ВК.Онигири кур.в с.тер.110г",
				UnitSize = 110,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Лапша Доширак Чан рамен с острой говядиной быстрого приготовления" },
				DisplayName = "Лапша Доширак Чан рамен с острой говядиной быстрого приготовления",
				Kcal = 420,
				Protein = 8.5,
				Fat = 14,
				Carb = 66,
				ShelfLifeDays = 360,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Овощи на пару с куриной грудкой" },
				DisplayName = "Овощи на пару с куриной грудкой",
				Kcal = 82,
				Protein = 8.7,
				Fat = 3.7,
				Carb = 3.6,
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Оливье с ветчиной" },
				DisplayName = "Оливье с ветчиной",
				Kcal = 144,
				Protein = 6,
				Fat = 9.5,
				Carb = 8.5,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "L.ВК.Онигири КУРИЦА/ОГУРЕЦ 110г", "Онигири Lab Вкуса Курица и Огурец" },
				DisplayName = "Онигири Lab Вкуса Курица и Огурец",
				Kcal = 188,
				Protein = 5.5,
				Fat = 6,
				Carb = 28,
				UnitSize = 110,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "L.ВК.Онигири СЛ.УНАГИ кур.100г", "Онигири Lab Вкуса Сливочный Унаги с курицей" },
				DisplayName = "Онигири Lab Вкуса Сливочный Унаги с курицей",
				Kcal = 157,
				Protein = 6.3,
				Fat = 2.4,
				Carb = 27.4,
				UnitSize = 100,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "ОТТОГИ Лап.РАМ.НЕЖ.вк.сыра 111г" },
				DisplayName = "ОТТОГИ Лап.РАМ.НЕЖ.вк.сыра 111г",
				Kcal = 396,
				Protein = 9.2,
				Fat = 12.5,
				Carb = 61.6,
				UnitSize = 111,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 360,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 7.8 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.42 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 175 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 215 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 19 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.0 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.1 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Паста Болоньезе" },
				DisplayName = "Паста Болоньезе",
				Kcal = 158,
				Protein = 6.7,
				Fat = 5.7,
				Carb = 20,
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Пицца Двойной пепперони 30см" },
				DisplayName = "Пицца Двойной пепперони 30см",
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Пицца Мясная слайс" },
				DisplayName = "Пицца Мясная слайс",
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Пицца Фирменная слайс" },
				DisplayName = "Пицца Фирменная слайс",
				ShelfLifeDays = 30
			},

#endregion Готовые блюда (Ready Meals)

#region Масла и жиры (Oils & Fats)

			new ProductEntity
			{
				NameAliases = new List<string> { "ЗОЛ.СЕМ.Масло ПОДСОЛН.раф. 0.5л" },
				DisplayName = "ЗОЛ.СЕМ.Масло ПОДСОЛН.раф. 0.5л",
				Kcal = 899,
				Protein = 0,
				Fat = 100,
				Carb = 0,
				UnitSize = 500,
				DefaultUnit = UnitSizeType.Milliliter,
				ShelfLifeDays = 365,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин E"].Id, AmountPerBase = 30 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин K"].Id, AmountPerBase = 60 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Масло Вкус & Польза кунжутное нерафинированное" },
				DisplayName = "Масло Вкус & Польза кунжутное нерафинированное",
				Kcal = 898,
				Protein = 0,
				Fat = 99.8,
				Carb = 0,
				ShelfLifeDays = 365,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин E"].Id, AmountPerBase = 30 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин K"].Id, AmountPerBase = 60 }
				]
			},

#endregion Масла и жиры (Oils & Fats)

#region Яйца (Eggs)

			new ProductEntity
			{
				NameAliases = new List<string> { "Яйца Свердловская ПФ Свердловское куриные пищевые столовые С1" },
				DisplayName = "Яйца Свердловская ПФ Свердловское куриные пищевые столовые С1",
				Kcal = 160,
				Protein = 12.8,
				Fat = 11.8,
				Carb = 1.0,
				UnitSize = 650,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 3,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},
			new ProductEntity
			{
				NameAliases = new List<string> { "Яйцо куриное Вараксино Деревенское С0", "СВ.ПФ Яйца АЙС.кур.пищ.СО 10шт" },
				DisplayName = "Яйцо куриное",
				Kcal = 157,
				Protein = 12.7,
				Fat = 11.5,
				Carb = 0.7,
				UnitSize = 700,
				DefaultUnit = UnitSizeType.Gram,
				ShelfLifeDays = 25,
				ProductNutrients =
				[
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B3"].Id, AmountPerBase = 9 },
					new ProductNutrientEntity { NutrientId = nutrients["Витамин B6"].Id, AmountPerBase = 0.5 },
					new ProductNutrientEntity { NutrientId = nutrients["Фосфор (P)"].Id, AmountPerBase = 190 },
					new ProductNutrientEntity { NutrientId = nutrients["Калий (K)"].Id, AmountPerBase = 240 },
					new ProductNutrientEntity { NutrientId = nutrients["Селен (Se)"].Id, AmountPerBase = 22 },
					new ProductNutrientEntity { NutrientId = nutrients["Цинк (Zn)"].Id, AmountPerBase = 1.2 },
					new ProductNutrientEntity { NutrientId = nutrients["Железо (Fe)"].Id, AmountPerBase = 1.3 }
				]
			},

#endregion Яйца (Eggs)

#region Прочее (Other)

			new ProductEntity
			{
				IsActive = false,
				NameAliases = new List<string> { "COLG.З/щ КЛАССИКА ЗДОР.ср.ж.2шт", "COLG.З/щ КЛАССИКА ЗДОР.ср.ж." },
				DisplayName = "COLG.З/щ КЛАССИКА ЗДОР.ср.ж.2шт"
			},
			new ProductEntity
			{
				IsActive = false,
				NameAliases = new List<string> { "Заботимся о температуре заказа" },
				DisplayName = "Заботимся о температуре заказа",
				ShelfLifeDays = 30
			},
			new ProductEntity
			{
				IsActive = false,
				NameAliases = new List<string> { "Пакет ПЯТЕРОЧКА 65х40см", "Пакет ПЯТЕРОЧКА", "ПЯТЕР.Пакет МАЙКА д/п.пр.", "Пакет МАЙКА", "ПЯТЕРОЧКА Пакет майка зел.30х57" },
				DisplayName = "Пакет ПЯТЕРОЧКА МАЙКА"
			}

#endregion Прочее (Other)

		];

		foreach (var product in products)
		{
			product.Id = DeterministicGuid.FromString(product.DisplayName);
			product.UpdatedAt = DateTime.Now;
		}
		return products;
	}
}