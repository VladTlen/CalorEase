using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastucture.Data;

public class CalorEaseDbContext : DbContext
{
	public CalorEaseDbContext(DbContextOptions<CalorEaseDbContext> options) : base(options) { }

	public DbSet<UserEntity> Users { get; set; }
	public DbSet<UserLoginEntity> UserLogins { get; set; }
	public DbSet<UserProfileEntity> UserProfiles { get; set; }
	public DbSet<GroupEntity> Groups { get; set; }
	public DbSet<EmailAccountEntity> EmailAccounts { get; set; }
	public DbSet<UserEmailAccountAccessEntity> UserEmailAccountAccess { get; set; }
	public DbSet<MessageEntity> Messages { get; set; }
	public DbSet<ReceiptEntity> Receipts { get; set; }
	public DbSet<ReceiptItemEntity> ReceiptItems { get; set; }
	public DbSet<ProductEntity> Products { get; set; }
	public DbSet<ProductCandidateEntity> ProductCandidates { get; set; }
	public DbSet<ProductNutrientEntity> ProductNutrients { get; set; }
	public DbSet<NutrientEntity> Nutrients { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.ApplyConfigurationsFromAssembly(typeof(CalorEaseDbContext).Assembly);
		base.OnModelCreating(modelBuilder);
	}
}
