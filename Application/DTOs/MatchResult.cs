namespace Application.DTOs;

public class MatchResult
{
	public string? BestMatch { get; set; }
	public int Score { get; set; }
	public bool IsMatched => BestMatch != null && Score > 0;
}
