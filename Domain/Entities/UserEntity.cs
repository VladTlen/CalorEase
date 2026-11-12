namespace Domain.Entities;

public class UserEntity
{
	public Guid Id { get; set; } = Guid.NewGuid();
	public long TelegramChatId { get; set; }
	public string? DisplayName { get; set; }
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public List<UserEmailAccountAccessEntity> UserEmailAccounts { get; set; } = new();
}
