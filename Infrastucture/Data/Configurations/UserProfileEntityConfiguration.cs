using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastucture.Data.Configurations;

public class UserProfileEntityConfiguration : IEntityTypeConfiguration<UserProfileEntity>
{
	public void Configure(EntityTypeBuilder<UserProfileEntity> builder)
	{
		builder.HasKey(x => x.Id);
		builder.Property(x => x.ActivityLevel).HasConversion<string>().HasMaxLength(20);
		builder.Property(x => x.Goal).HasConversion<string>().HasMaxLength(20);

		var converter = new ValueConverter<DateTime, DateTime>(
			d => d,
			d => DateTime.SpecifyKind(d, DateTimeKind.Utc));

		builder.Property(x => x.CreatedAt).HasConversion(converter).HasColumnType("timestamp with time zone");
		builder.Property(x => x.UpdatedAt).HasConversion(converter).HasColumnType("timestamp with time zone");

		builder.HasOne(x => x.User)
			.WithOne(x => x.Profile)
			.HasForeignKey<UserProfileEntity>(x => x.UserId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.HasIndex(x => x.UserId).IsUnique();
	}
}
