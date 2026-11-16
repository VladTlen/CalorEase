using Domain.Entities;
using Domain.Enums;
using Infrastucture.Data;
using Microsoft.EntityFrameworkCore;

namespace CalorEase.Web;

public sealed class SettingsService(
	CalorEaseDbContext db,
	CurrentUserService currentUser)
{
	public async Task<UserProfileEntity> GetOrCreateAsync(CancellationToken ct = default)
	{
		var user = await currentUser.GetUserAsync(ct)
			?? throw new InvalidOperationException("Пользователь не авторизован.");

		if (user.Profile is not null)
			return user.Profile;

		var profile = new UserProfileEntity { UserId = user.Id };
		db.UserProfiles.Add(profile);
		await db.SaveChangesAsync(ct);
		return profile;
	}

	public async Task SaveAsync(UserProfileEntity profile, CancellationToken ct = default)
	{
		profile.UpdatedAt = DateTime.UtcNow;
		db.UserProfiles.Update(profile);
		await db.SaveChangesAsync(ct);
	}

	public static NutritionTargets SuggestTargets(
		double? weightKg,
		double? heightCm,
		int? ageYears,
		ActivityLevel activity,
		NutritionGoal goal)
	{
		var weight = weightKg ?? 70;
		var height = heightCm ?? 170;
		var age = ageYears ?? 30;

		var bmr = 10 * weight + 6.25 * height - 5 * age + 5;
		var activityFactor = activity switch
		{
			ActivityLevel.Sedentary => 1.2,
			ActivityLevel.Light => 1.375,
			ActivityLevel.Moderate => 1.55,
			ActivityLevel.Active => 1.725,
			ActivityLevel.VeryActive => 1.9,
			_ => 1.55
		};
		var goalFactor = goal switch
		{
			NutritionGoal.Lose => 0.85,
			NutritionGoal.Gain => 1.10,
			_ => 1.0
		};

		var kcal = Math.Round(bmr * activityFactor * goalFactor / 10) * 10;
		var protein = Math.Round(weight * 1.6);
		var fat = Math.Round(kcal * 0.28 / 9);
		var carb = Math.Max(0, Math.Round((kcal - protein * 4 - fat * 9) / 4));

		return new NutritionTargets
		{
			Kcal = kcal,
			Protein = protein,
			Fat = fat,
			Carb = carb
		};
	}
}
