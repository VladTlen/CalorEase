using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastucture.Data.Configurations;

public class MessageEntityConfiguration : IEntityTypeConfiguration<MessageEntity>
{
	public void Configure(EntityTypeBuilder<MessageEntity> builder)
	{
		builder.HasKey(x => x.Id);
		builder.Property(x => x.EmailAccountId).IsRequired();
		builder.Property(x => x.MessageId).IsRequired().HasMaxLength(255);
		builder.Property(x => x.Sender).HasMaxLength(255);
		builder.Property(x => x.Subject).HasMaxLength(500);
		builder.Property(x => x.HtmlBody);

		var dateTimeConverter = new ValueConverter<DateTime, DateTime>(
			d => d, 
			d => DateTime.SpecifyKind(d, DateTimeKind.Utc));

		builder.Property(x => x.ReceivedAt)
			   .HasConversion(dateTimeConverter)
			   .HasColumnType("timestamp with time zone");

		builder.Property(x => x.CreatedAt)
			   .HasConversion(dateTimeConverter)
			   .HasColumnType("timestamp with time zone");

		builder.HasOne<EmailAccountEntity>()
			   .WithMany()
			   .HasForeignKey(x => x.EmailAccountId)
			   .OnDelete(DeleteBehavior.Restrict);

		builder.HasIndex(x => new { x.EmailAccountId, x.MessageId }).IsUnique();
		builder.HasIndex(x => new { x.EmailAccountId, x.ReceivedAt });
		builder.HasIndex(x => x.Sender);
	}
}
