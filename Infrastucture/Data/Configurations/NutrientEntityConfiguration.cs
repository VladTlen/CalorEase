using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastucture.Data.Configurations;

public class NutrientEntityConfiguration : IEntityTypeConfiguration<NutrientEntity>
{
	public void Configure(EntityTypeBuilder<NutrientEntity> builder)
	{
		builder.HasKey(x => x.Id);
		builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
		builder.Property(x => x.Unit).IsRequired().HasMaxLength(20);
		builder.Property(x => x.Description).HasMaxLength(500);

		var dateTimeConverter = new ValueConverter<DateTime, DateTime>(
			d => d,
			d => DateTime.SpecifyKind(d, DateTimeKind.Utc));

		builder.Property(x => x.CreatedAt)
			   .HasConversion(dateTimeConverter)
			   .HasColumnType("timestamp with time zone");

		builder.Property(x => x.UpdatedAt)
			   .HasConversion(dateTimeConverter)
			   .HasColumnType("timestamp with time zone");

		builder.HasIndex(x => x.Name).IsUnique();
		builder.HasIndex(x => x.IsActive);
	}
}
