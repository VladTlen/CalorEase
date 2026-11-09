using System.Security.Cryptography;
using System.Text;

namespace Infrastucture.Helpers;

public static class DeterministicGuid
{
	// Возвращает 16-байтный MD5-хеш от нормализованной строки и создаёт Guid из него.
	// НЕ безопасно для криптографии, но идеально для детерминированного id.
	public static Guid FromString(string input)
	{
		if (input == null) input = "";
		// нормализуй одинаково везде: trim + lower invariant
		var normalized = input.Trim().ToLowerInvariant();

		using var md5 = MD5.Create();
		var bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(normalized)); // 16 байт
		return new Guid(bytes);
	}
}
