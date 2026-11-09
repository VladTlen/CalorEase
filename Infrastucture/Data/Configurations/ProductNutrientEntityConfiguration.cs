using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastucture.Data.Configurations;

public class ProductNutrientEntityConfiguration : IEntityTypeConfiguration<ProductNutrientEntity>
{
	public void Configure(EntityTypeBuilder<ProductNutrientEntity> builder)
	{
		builder.HasKey(x => x.Id);
		builder.Property(x => x.BaseUnit).IsRequired().HasMaxLength(10);

		builder.HasOne(x => x.Product)
			   .WithMany(x => x.ProductNutrients)
			   .HasForeignKey(x => x.ProductId)
			   .OnDelete(DeleteBehavior.Cascade);

		builder.HasOne(x => x.Nutrient)
			   .WithMany()
			   .HasForeignKey(x => x.NutrientId)
			   .OnDelete(DeleteBehavior.Restrict);

		builder.HasIndex(x => x.ProductId);
		builder.HasIndex(x => x.NutrientId);
		builder.HasIndex(x => new { x.ProductId, x.NutrientId }).IsUnique();
	}
}
