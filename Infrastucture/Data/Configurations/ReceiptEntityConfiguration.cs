using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastucture.Data.Configurations;

public class ReceiptEntityConfiguration : IEntityTypeConfiguration<ReceiptEntity>
{
	public void Configure(EntityTypeBuilder<ReceiptEntity> builder)
	{
		builder.HasKey(x => x.Id);
		builder.Property(x => x.EmailAccountId).IsRequired();
		builder.HasOne<EmailAccountEntity>()
			   .WithMany()
			   .HasForeignKey(x => x.EmailAccountId)
			   .OnDelete(DeleteBehavior.Restrict);
		builder.Property(x => x.Status).HasConversion<string>();
		builder.Property(x => x.ErrorMessage).HasMaxLength(500);
		builder.Property(x => x.StoreName).HasMaxLength(200);

		builder.HasOne(x => x.Message)
			   .WithMany(x => x.Receipts)
			   .HasForeignKey(x => x.MessageEntityId)
			   .OnDelete(DeleteBehavior.Cascade);

		var dateTimeConverter = new ValueConverter<DateTime, DateTime>(
			d => d,
			d => DateTime.SpecifyKind(d, DateTimeKind.Utc));

		var nullableDateTimeConverter = new ValueConverter<DateTime?, DateTime?>(
			d => d,
			d => d.HasValue ? DateTime.SpecifyKind(d.Value, DateTimeKind.Utc) : d);

		builder.Property(x => x.PurchaseAt)
			   .HasConversion(nullableDateTimeConverter)
			   .HasColumnType("timestamp with time zone");

		builder.Property(x => x.CreatedAt)
			   .HasConversion(dateTimeConverter)
			   .HasColumnType("timestamp with time zone");
		builder.Property(x => x.DeletedAt)
			   .HasConversion(nullableDateTimeConverter)
			   .HasColumnType("timestamp with time zone");

		builder.Property(x => x.Status)
			   .HasConversion<string>()
			   .HasMaxLength(20);

		builder.HasIndex(x => x.PurchaseAt);
		builder.HasIndex(x => x.Status);
		builder.HasIndex(x => x.IsDeleted);
	}
}
