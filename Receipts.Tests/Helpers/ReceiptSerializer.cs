using Receipts.Tests.Models;
using System.Text.Json;

namespace Receipts.Tests.Helpers;

public static class ReceiptSerializer
{
	private static readonly JsonSerializerOptions Options = new()
	{
		WriteIndented = true,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	public static void SaveToFile(
	TestReceipt receipt,
	string filePath)
	{
		var json = Serialize(receipt);

		File.WriteAllText(filePath, json);
	}

	public static string Serialize(TestReceipt receipt)
	{
		return JsonSerializer.Serialize(receipt, Options);
	}

	public static TestReceipt Deserialize(string filePath)
	{
		var json = File.ReadAllText(filePath);

		return JsonSerializer.Deserialize<TestReceipt>(json, Options)
			   ?? throw new InvalidOperationException(
				   "Не удалось десериализовать TestReceipt.");
	}
}
