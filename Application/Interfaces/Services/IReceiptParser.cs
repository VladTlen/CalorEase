using Domain.Entities;

namespace Application.Interfaces.Services;

public interface IReceiptParser
{
	string Version { get; }
	string Sender { get; }

	ReceiptEntity Parse(string text, CancellationToken ct = default);
}
