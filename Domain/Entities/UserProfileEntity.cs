using Domain.Enums;

namespace Domain.Entities;

public class UserProfileEntity
{
	public Guid Id { get; set; } = Guid.NewGuid();
	public Guid UserId { get; set; }
	public UserEntity User { get; set; } = null!;
	public double? WeightKg { get; set; }
	public double? HeightCm { get; set; }
	public int? AgeYears { get; set; }
	public ActivityLevel ActivityLevel { get; set; } = ActivityLevel.Moderate;
	public NutritionGoal Goal { get; set; } = NutritionGoal.Maintain;
	public double TargetKcal { get; set; } = 2000;
	public double TargetProtein { get; set; } = 100;
	public double TargetFat { get; set; } = 70;
	public double TargetCarb { get; set; } = 250;
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
