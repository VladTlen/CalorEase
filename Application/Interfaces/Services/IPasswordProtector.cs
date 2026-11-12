namespace Application.Interfaces.Services;

public interface IPasswordProtector
{
	string Protect(string plainText);
	string Unprotect(string protectedText);
}
