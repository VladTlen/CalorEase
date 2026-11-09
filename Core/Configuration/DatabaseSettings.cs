using Core.Interfaces;

namespace Core.Configuration;

public class DatabaseSettings : IDatabaseSettings
{
	public required string ConnectionString { get; set; }
}
