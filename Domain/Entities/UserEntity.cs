namespace Domain.Entities;

public class UserEntity
{
	public Guid Id { get; set; } = Guid.NewGuid();
	public long? TelegramChatId { get; set; }
	public string? DisplayName { get; set; }
	public Guid? GroupId { get; set; }
	public GroupEntity? Group { get; set; }
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public List<UserEmailAccountAccessEntity> UserEmailAccounts { get; set; } = new();
	public List<UserLoginEntity> Logins { get; set; } = new();
	public UserProfileEntity? Profile { get; set; }
}
