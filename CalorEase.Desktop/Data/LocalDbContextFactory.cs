using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.IO;

namespace CalorEase.Desktop.Data;

public class LocalDbContextFactory : IDesignTimeDbContextFactory<LocalDbContext>
{
	public LocalDbContext CreateDbContext(string[] args)
	{
		var optionsBuilder = new DbContextOptionsBuilder<LocalDbContext>();
		var dbPath = Path.Combine(AppContext.BaseDirectory, "calorease.db");
		optionsBuilder.UseSqlite($"Data Source={dbPath}");
		return new LocalDbContext(optionsBuilder.Options);
	}
}
