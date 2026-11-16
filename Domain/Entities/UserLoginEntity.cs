namespace Domain.Entities;

public class UserLoginEntity
{
	public Guid Id { get; set; } = Guid.NewGuid();
	public Guid UserId { get; set; }
	public UserEntity User { get; set; } = null!;
	public string Provider { get; set; } = "";
	public string ProviderSubject { get; set; } = "";
	public string Email { get; set; } = "";
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
