using Application.Interfaces.Services;
using System.Security.Cryptography;
using System.Text;

namespace Infrastucture.Security;

public sealed class AesGcmPasswordProtector : IPasswordProtector
{
	private const int NonceSize = 12;
	private const int TagSize = 16;
	private readonly byte[] _key;

	public AesGcmPasswordProtector()
	{
		_key = LoadKey();
	}

	public string Protect(string plainText)
	{
		var plainBytes = Encoding.UTF8.GetBytes(plainText);
		var nonce = RandomNumberGenerator.GetBytes(NonceSize);
		var cipherBytes = new byte[plainBytes.Length];
		var tag = new byte[TagSize];

		using var aes = new AesGcm(_key, TagSize);
		aes.Encrypt(nonce, plainBytes, cipherBytes, tag);

		var payload = new byte[NonceSize + cipherBytes.Length + TagSize];
		Buffer.BlockCopy(nonce, 0, payload, 0, NonceSize);
		Buffer.BlockCopy(cipherBytes, 0, payload, NonceSize, cipherBytes.Length);
		Buffer.BlockCopy(tag, 0, payload, NonceSize + cipherBytes.Length, TagSize);

		return Convert.ToBase64String(payload);
	}

	public string Unprotect(string protectedText)
	{
		var payload = Convert.FromBase64String(protectedText);
		if (payload.Length < NonceSize + TagSize)
			throw new CryptographicException("Некорректный формат зашифрованного пароля.");

		var cipherLength = payload.Length - NonceSize - TagSize;
		var nonce = payload.AsSpan(0, NonceSize);
		var cipherBytes = payload.AsSpan(NonceSize, cipherLength);
		var tag = payload.AsSpan(NonceSize + cipherLength, TagSize);
		var plainBytes = new byte[cipherLength];

		using var aes = new AesGcm(_key, TagSize);
		aes.Decrypt(nonce, cipherBytes, tag, plainBytes);

		return Encoding.UTF8.GetString(plainBytes);
	}

	private static byte[] LoadKey()
	{
		var encodedKey = Environment.GetEnvironmentVariable("EMAIL_ENCRYPTION_KEY");
		if (string.IsNullOrWhiteSpace(encodedKey))
		{
			throw new InvalidOperationException(
				"EMAIL_ENCRYPTION_KEY не задан. Укажите base64-ключ длиной 32 байта в переменной окружения.");
		}

		byte[] key;
		try
		{
			key = Convert.FromBase64String(encodedKey);
		}
		catch (FormatException ex)
		{
			throw new InvalidOperationException(
				"EMAIL_ENCRYPTION_KEY должен быть base64-строкой длиной 32 байта.", ex);
		}

		if (key.Length != 32)
		{
			throw new InvalidOperationException(
				"EMAIL_ENCRYPTION_KEY должен декодироваться в 32 байта.");
		}

		return key;
	}
}
