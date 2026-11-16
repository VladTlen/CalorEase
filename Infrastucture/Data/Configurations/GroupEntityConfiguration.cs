using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastucture.Data.Configurations;

public class GroupEntityConfiguration : IEntityTypeConfiguration<GroupEntity>
{
	public void Configure(EntityTypeBuilder<GroupEntity> builder)
	{
		builder.HasKey(x => x.Id);
		builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
		builder.Property(x => x.CreatedAt)
			.HasConversion(new ValueConverter<DateTime, DateTime>(
				d => d,
				d => DateTime.SpecifyKind(d, DateTimeKind.Utc)))
			.HasColumnType("timestamp with time zone");

		builder.HasOne(x => x.OwnerUser)
			.WithMany()
			.HasForeignKey(x => x.OwnerUserId)
			.OnDelete(DeleteBehavior.SetNull);

		builder.HasMany(x => x.Users)
			.WithOne(x => x.Group)
			.HasForeignKey(x => x.GroupId)
			.OnDelete(DeleteBehavior.SetNull);

		builder.HasMany(x => x.EmailAccounts)
			.WithOne(x => x.Group)
			.HasForeignKey(x => x.GroupId)
			.OnDelete(DeleteBehavior.SetNull);
	}
}
