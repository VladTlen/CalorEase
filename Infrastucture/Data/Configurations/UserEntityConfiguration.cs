using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastucture.Data.Configurations;

public class UserEntityConfiguration : IEntityTypeConfiguration<UserEntity>
{
	public void Configure(EntityTypeBuilder<UserEntity> builder)
	{
		builder.HasKey(x => x.Id);
		builder.Property(x => x.TelegramChatId).IsRequired();
		builder.Property(x => x.DisplayName).HasMaxLength(200);

		var dateTimeConverter = new ValueConverter<DateTime, DateTime>(
			d => d,
			d => DateTime.SpecifyKind(d, DateTimeKind.Utc));

		builder.Property(x => x.CreatedAt)
			   .HasConversion(dateTimeConverter)
			   .HasColumnType("timestamp with time zone");

		builder.HasIndex(x => x.TelegramChatId).IsUnique();
	}
}
