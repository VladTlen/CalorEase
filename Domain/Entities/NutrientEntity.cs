namespace Domain.Entities;

public class NutrientEntity
{
	public Guid Id { get; set; }
	public string Name { get; set; } = "";
	public string Unit { get; set; } = "";
	public string? Description { get; set; }
	public bool IsActive { get; set; } = true;
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
