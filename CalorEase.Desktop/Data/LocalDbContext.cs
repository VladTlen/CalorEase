using CalorEase.Desktop.Models;
using Microsoft.EntityFrameworkCore;

namespace CalorEase.Desktop.Data;

public class LocalDbContext : DbContext
{
	public LocalDbContext(DbContextOptions<LocalDbContext> options) : base(options) { }
	public DbSet<ConsumptionRecord> Consumptions { get; set; }
	public DbSet<ProductConsumptionSettingsRecord> ConsumptionSettings { get; set; }
	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<ConsumptionRecord>(entity =>
		{
			entity.HasKey(e => e.Id);
			entity.Property(e => e.ProductId).IsRequired();
			entity.Property(e => e.Quantity).IsRequired();
			entity.Property(e => e.ConsumedAt).IsRequired();
			entity.HasIndex(e => e.ProductId);
			entity.HasIndex(e => e.ConsumedAt);
		});

		modelBuilder.Entity<ProductConsumptionSettingsRecord>(entity =>
		{
			entity.HasKey(e => e.ProductId);
			entity.Property(e => e.Mode).IsRequired();
			entity.Property(e => e.Quantity).IsRequired();
			entity.Property(e => e.Unit).HasMaxLength(10);
			entity.Property(e => e.DaysOfWeekCsv).HasMaxLength(50);
		});
	}
}
