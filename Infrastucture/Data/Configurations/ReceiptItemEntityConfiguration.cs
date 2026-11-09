using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastucture.Data.Configurations;

public class ReceiptItemEntityConfiguration : IEntityTypeConfiguration<ReceiptItemEntity>
{
	public void Configure(EntityTypeBuilder<ReceiptItemEntity> builder)
	{
		builder.HasKey(x => x.Id);
		builder.Property(x => x.RawName).IsRequired().HasMaxLength(500);
		builder.Property(x => x.QuantityUnit).HasMaxLength(10);

		builder.HasOne(x => x.Receipt)
			   .WithMany(x => x.Items)
			   .HasForeignKey(x => x.ReceiptEntityId)
			   .OnDelete(DeleteBehavior.Cascade);

		builder.HasOne(x => x.Product)
			   .WithMany()
			   .HasForeignKey(x => x.ProductId)
			   .OnDelete(DeleteBehavior.SetNull);

		var nullableDateTimeConverter = new ValueConverter<DateTime?, DateTime?>(
			d => d,
			d => d.HasValue ? DateTime.SpecifyKind(d.Value, DateTimeKind.Utc) : d);

		builder.Property(x => x.ExpirationDate)
			   .HasConversion(nullableDateTimeConverter)
			   .HasColumnType("timestamp with time zone");

		builder.Property(x => x.Status)
			   .HasConversion<string>()
			   .HasMaxLength(20);

		builder.HasIndex(x => x.ReceiptEntityId);
		builder.HasIndex(x => x.ProductId);
		builder.HasIndex(x => x.RawName);
	}
}
