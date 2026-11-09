namespace Mail.Configuration;

public class EmailConfiguration
{
	public required string Address { get; init; }
	public required string AppPassword { get; init; }
	public IReadOnlyList<string> Senders { get; init; } = [];
}
