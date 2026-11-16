namespace CalorEase;

public static class EnvFileLoader
{
	public static void Load(params string[] startDirectories)
	{
		foreach (var start in startDirectories.Where(x => !string.IsNullOrWhiteSpace(x)))
		{
			var directory = new DirectoryInfo(start);
			for (var depth = 0; depth < 5 && directory is not null; depth++)
			{
				var path = Path.Combine(directory.FullName, ".env");
				if (File.Exists(path))
				{
					LoadFile(path);
					return;
				}

				directory = directory.Parent;
			}
		}
	}

	private static void LoadFile(string path)
	{
		foreach (var rawLine in File.ReadLines(path))
		{
			var line = rawLine.Trim();
			if (line.Length == 0 || line.StartsWith('#'))
				continue;

			var separator = line.IndexOf('=');
			if (separator <= 0)
				continue;

			var key = line[..separator].Trim();
			if (string.IsNullOrWhiteSpace(key))
				continue;

			var value = line[(separator + 1)..].Trim();
			if (value.Length >= 2 &&
				((value[0] == '"' && value[^1] == '"') || (value[0] == '\'' && value[^1] == '\'')))
				value = value[1..^1];

			if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(key)))
				Environment.SetEnvironmentVariable(key, value);
		}
	}
}
