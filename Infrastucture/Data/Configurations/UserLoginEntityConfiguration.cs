using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastucture.Data.Configurations;

public class UserLoginEntityConfiguration : IEntityTypeConfiguration<UserLoginEntity>
{
	public void Configure(EntityTypeBuilder<UserLoginEntity> builder)
	{
		builder.HasKey(x => x.Id);
		builder.Property(x => x.Provider).IsRequired().HasMaxLength(50);
		builder.Property(x => x.ProviderSubject).IsRequired().HasMaxLength(255);
		builder.Property(x => x.Email).IsRequired().HasMaxLength(320);
		builder.Property(x => x.CreatedAt)
			.HasConversion(new ValueConverter<DateTime, DateTime>(
				d => d,
				d => DateTime.SpecifyKind(d, DateTimeKind.Utc)))
			.HasColumnType("timestamp with time zone");

		builder.HasOne(x => x.User)
			.WithMany(x => x.Logins)
			.HasForeignKey(x => x.UserId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.HasIndex(x => new { x.Provider, x.ProviderSubject }).IsUnique();
		builder.HasIndex(x => x.Email);
	}
}
