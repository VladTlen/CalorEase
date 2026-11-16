using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;

namespace Infrastucture.Data.Configurations;

public class ProductEntityConfiguration : IEntityTypeConfiguration<ProductEntity>
{
	public void Configure(EntityTypeBuilder<ProductEntity> builder)
	{
		builder.HasKey(x => x.Id);
		builder.Property(x => x.DisplayName).IsRequired().HasMaxLength(200);
		builder.Property(x => x.Category).HasMaxLength(100);

		//builder.Property(x => x.NameAliases)
		//	.HasColumnType("text[]");

		builder.Property(x => x.NameAliases)
			.HasColumnType("jsonb")
			.HasConversion(
				v => JsonSerializer.Serialize(v),
				v => JsonSerializer.Deserialize<List<string>>(v) ?? new List<string>()
			);

		var dateTimeConverter = new ValueConverter<DateTime, DateTime>(
			v => v.ToUniversalTime(),
			v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
		);

		builder.Property(x => x.UpdatedAt)
			   .HasConversion(dateTimeConverter)
			   .HasColumnType("timestamp with time zone");

		builder.Property(p => p.DefaultUnit)
			.HasConversion<string>()
			.HasMaxLength(20);

		builder.Property(x => x.UpdatedAt);
		builder.HasIndex(x => x.DisplayName);
		builder.HasIndex(x => x.IsIgnored);
		builder.HasIndex(x => x.IsActive);
	}
}