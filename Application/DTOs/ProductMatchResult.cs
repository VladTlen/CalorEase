namespace Application.DTOs;

public class ProductMatchResult
{
	public Guid? ProductId { get; set; }
	public string? BestMatch { get; set; }
	public int Score { get; set; }
	public int? ShelfLifeDays { get; set; }
	public bool IsMatched => ProductId.HasValue && Score > 0;
}