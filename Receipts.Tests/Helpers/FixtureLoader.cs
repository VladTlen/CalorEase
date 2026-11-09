using System.Text.Json;

namespace Receipts.Tests.Helpers;

public static class FixtureLoader
{
	public static string LoadHtml(string shop, string fileName)
	{
		return File.ReadAllText(Path.Combine(
			AppContext.BaseDirectory,
			"Fixtures",
			shop,
			fileName));
	}

	public static T LoadJson<T>(string shop, string fileName)
	{
		var path = Path.Combine(
			AppContext.BaseDirectory,
			"Fixtures",
			shop,
			fileName);

		var json = File.ReadAllText(path);

		return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true
		})!;
	}

	public static IEnumerable<object[]> GetTestCases(string shop)
	{
		var dir = Path.Combine(
			AppContext.BaseDirectory,
			"Fixtures",
			shop);

		var htmlFiles = Directory.GetFiles(dir, "*.html");

		foreach (var htmlPath in htmlFiles)
		{
			var fileName = Path.GetFileName(htmlPath);
			var expectedJson = Path.ChangeExtension(fileName, ".expected.json");

			yield return new object[]
			{
				fileName,
				expectedJson
			};
		}
	}
}
