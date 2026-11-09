using Domain.Entities;
using Infrastucture.Helpers;

namespace Infrastucture.SeedData;

public class NutrientSeedData
{
	public static List<NutrientEntity> Nutrients()
	{
		var b1 = "Витамин B1";
		var b2 = "Витамин B2";
		var b3 = "Витамин B3";
		var b6 = "Витамин B6";
		var b12 = "Витамин B12";
		var p = "Фосфор (P)";
		var k = "Калий (K)";
		var se = "Селен (Se)";
		var zn = "Цинк (Zn)";
		var fe = "Железо (Fe)";
		var mg = "Магний (Mg)";
		var i = "Йод (I)";
		var na = "Натрий (Na)";
		var a = "Витамин A";
		var d = "Витамин D";
		var mn = "Марганец (Mn)";
		var ca = "Кальций (Ca)";
		var e = "Витамин E";
		var vitaminK = "Витамин K";


		var unitMgName = "мг";
		var unitMkgName = "мкг";

		return
		[
			new NutrientEntity { Id = DeterministicGuid.FromString(b1), Name = b1, Unit = unitMgName },
			new NutrientEntity { Id = DeterministicGuid.FromString(b2), Name = b2, Unit = unitMgName },
			new NutrientEntity { Id = DeterministicGuid.FromString(b3), Name = b3, Unit = unitMgName },
			new NutrientEntity { Id = DeterministicGuid.FromString(b6), Name = b6, Unit = unitMgName },
			new NutrientEntity { Id = DeterministicGuid.FromString(b12), Name = b12, Unit = unitMkgName },

			new NutrientEntity { Id = DeterministicGuid.FromString(p), Name = p, Unit = unitMgName },
			new NutrientEntity { Id = DeterministicGuid.FromString(k), Name = k, Unit = unitMgName },
			new NutrientEntity { Id = DeterministicGuid.FromString(se), Name = se, Unit = unitMkgName },
			new NutrientEntity { Id = DeterministicGuid.FromString(zn), Name = zn, Unit = unitMgName },
			new NutrientEntity { Id = DeterministicGuid.FromString(fe), Name = fe, Unit = unitMgName },
			new NutrientEntity { Id = DeterministicGuid.FromString(mg), Name = mg, Unit = unitMgName },
			new NutrientEntity { Id = DeterministicGuid.FromString(i), Name = i, Unit = unitMkgName },
			new NutrientEntity { Id = DeterministicGuid.FromString(na), Name = na, Unit = unitMgName },
			new NutrientEntity { Id = DeterministicGuid.FromString(a), Name = a, Unit = unitMkgName },
			new NutrientEntity { Id = DeterministicGuid.FromString(d), Name = d, Unit = unitMkgName },
			new NutrientEntity { Id = DeterministicGuid.FromString(mn), Name = mn, Unit = unitMgName },
			new NutrientEntity { Id = DeterministicGuid.FromString(ca), Name = ca, Unit = unitMgName },
			new NutrientEntity { Id = DeterministicGuid.FromString(e), Name = e, Unit = unitMgName },
			new NutrientEntity { Id = DeterministicGuid.FromString(vitaminK), Name = vitaminK, Unit = unitMkgName },
		];
	}
}
