using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastucture.Data.Configurations;

public class EmailAccountEntityConfiguration : IEntityTypeConfiguration<EmailAccountEntity>
{
	public void Configure(EntityTypeBuilder<EmailAccountEntity> builder)
	{
		builder.HasKey(x => x.Id);
		builder.Property(x => x.EmailAddress)
			   .IsRequired()
			   .HasMaxLength(320)
			   .HasConversion(v => v.ToLowerInvariant(), v => v);
		builder.Property(x => x.ImapHost)
			   .IsRequired()
			   .HasMaxLength(255)
			   .HasDefaultValue("imap.gmail.com");
		builder.Property(x => x.EncryptedPassword).IsRequired();
		builder.Property(x => x.Provider).HasConversion<string>().HasMaxLength(20);
		builder.Property(x => x.AuthType).HasConversion<string>().HasMaxLength(20);
		builder.Property(x => x.EncryptedRefreshToken).HasMaxLength(4000);
		builder.Property(x => x.OAuthScopes).HasMaxLength(1000);
		builder.Property(x => x.OAuthLastError).HasMaxLength(2000);
		builder.Property(x => x.IsActive).IsRequired();

		var nullableDateTimeConverter = new ValueConverter<DateTime?, DateTime?>(
			d => d,
			d => d.HasValue ? DateTime.SpecifyKind(d.Value, DateTimeKind.Utc) : d);

		var dateTimeConverter = new ValueConverter<DateTime, DateTime>(
			d => d,
			d => DateTime.SpecifyKind(d, DateTimeKind.Utc));

		builder.Property(x => x.LastFetchedAt)
			   .HasConversion(nullableDateTimeConverter)
			   .HasColumnType("timestamp with time zone");

		builder.Property(x => x.CreatedAt)
			   .HasConversion(dateTimeConverter)
			   .HasColumnType("timestamp with time zone");

		builder.Property(x => x.OAuthTokenExpiresAt)
			   .HasConversion(nullableDateTimeConverter)
			   .HasColumnType("timestamp with time zone");

		builder.HasOne(x => x.Owner)
			   .WithMany()
			   .HasForeignKey(x => x.OwnerUserId)
			   .OnDelete(DeleteBehavior.Restrict);

		builder.HasIndex(x => x.EmailAddress).IsUnique();
		builder.HasIndex(x => x.GroupId);
		builder.HasIndex(x => x.IsActive);
	}
}
