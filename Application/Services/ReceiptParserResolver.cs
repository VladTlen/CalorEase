using Application.Interfaces.Services;

namespace Application.Services;

public class ReceiptParserResolver : IReceiptParserResolver
{
	private readonly Dictionary<string, IReceiptParser> _parsers;

	public ReceiptParserResolver(IEnumerable<IReceiptParser> parsers)
	{
		_parsers = parsers.ToDictionary(
			p => p.Sender,
			p => p,
			StringComparer.OrdinalIgnoreCase);
	}

	public IReceiptParser? Resolve(string sender)
	{
		if (string.IsNullOrWhiteSpace(sender))
			return null;

		return _parsers.TryGetValue(sender, out var parser) ? parser : null;
	}
}
