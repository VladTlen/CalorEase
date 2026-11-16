namespace Domain.Entities;

public class GroupEntity
{
	public Guid Id { get; set; } = Guid.NewGuid();
	public string Name { get; set; } = "Моя группа";
	public Guid? OwnerUserId { get; set; }
	public UserEntity? OwnerUser { get; set; }
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public List<UserEntity> Users { get; set; } = new();
	public List<EmailAccountEntity> EmailAccounts { get; set; } = new();
}
