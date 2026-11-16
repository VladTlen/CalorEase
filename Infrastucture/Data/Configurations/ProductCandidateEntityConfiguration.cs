using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastucture.Data.Configurations;

public class ProductCandidateEntityConfiguration : IEntityTypeConfiguration<ProductCandidateEntity>
{
	public void Configure(EntityTypeBuilder<ProductCandidateEntity> builder)
	{
		builder.HasKey(x => x.Id);
		builder.Property(x => x.NormalizedName).IsRequired().HasMaxLength(500);
		builder.Property(x => x.RawName).IsRequired().HasMaxLength(500);
		builder.Property(x => x.Status)
			   .HasConversion<string>()
			   .HasMaxLength(20);
		builder.Property(x => x.LastError).HasMaxLength(2000);
		builder.Property(x => x.SourceUrl).HasMaxLength(1000);
		builder.Property(x => x.LookupModel).HasMaxLength(100);

		var dateTimeConverter = new ValueConverter<DateTime, DateTime>(
			d => d,
			d => DateTime.SpecifyKind(d, DateTimeKind.Utc));

		builder.Property(x => x.FirstSeenAt)
			   .HasConversion(dateTimeConverter)
			   .HasColumnType("timestamp with time zone");
		builder.Property(x => x.LastSeenAt)
			   .HasConversion(dateTimeConverter)
			   .HasColumnType("timestamp with time zone");
		builder.Property(x => x.CreatedAt)
			   .HasConversion(dateTimeConverter)
			   .HasColumnType("timestamp with time zone");
		builder.Property(x => x.UpdatedAt)
			   .HasConversion(dateTimeConverter)
			   .HasColumnType("timestamp with time zone");
		builder.Property(x => x.FilledAt)
			   .HasConversion(
				   new ValueConverter<DateTime?, DateTime?>(
					   d => d,
					   d => d.HasValue ? DateTime.SpecifyKind(d.Value, DateTimeKind.Utc) : d))
			   .HasColumnType("timestamp with time zone");

		builder.HasOne(x => x.Product)
			   .WithMany()
			   .HasForeignKey(x => x.ProductId)
			   .OnDelete(DeleteBehavior.SetNull);

		builder.HasIndex(x => x.NormalizedName).IsUnique();
		builder.HasIndex(x => x.Status);
		builder.HasIndex(x => x.Occurrences);
	}
}
