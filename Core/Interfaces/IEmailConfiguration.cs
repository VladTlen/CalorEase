namespace Core.Interfaces.Configuration;

public interface IEmailConfiguration
{
	string Address { get; }
	string AppPassword { get; }
	IReadOnlyList<string> Senders { get; }
}

