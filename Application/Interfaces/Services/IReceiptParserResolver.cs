namespace Application.Interfaces.Services;

public interface IReceiptParserResolver
{
	IReceiptParser? Resolve(string sender);
}
