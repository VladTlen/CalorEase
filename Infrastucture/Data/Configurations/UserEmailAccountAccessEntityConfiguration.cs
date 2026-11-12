using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastucture.Data.Configurations;

public class UserEmailAccountAccessEntityConfiguration : IEntityTypeConfiguration<UserEmailAccountAccessEntity>
{
	public void Configure(EntityTypeBuilder<UserEmailAccountAccessEntity> builder)
	{
		builder.HasKey(x => new { x.UserId, x.EmailAccountId });

		builder.Property(x => x.Role)
			   .HasConversion<string>()
			   .HasMaxLength(10)
			   .IsRequired();

		builder.HasOne(x => x.User)
			   .WithMany(x => x.UserEmailAccounts)
			   .HasForeignKey(x => x.UserId)
			   .OnDelete(DeleteBehavior.Cascade);

		builder.HasOne(x => x.EmailAccount)
			   .WithMany(x => x.Accesses)
			   .HasForeignKey(x => x.EmailAccountId)
			   .OnDelete(DeleteBehavior.Cascade);
	}
}
