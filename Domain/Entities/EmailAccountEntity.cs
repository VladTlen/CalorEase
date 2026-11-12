namespace Domain.Entities;

public class EmailAccountEntity
{
	public Guid Id { get; set; } = Guid.NewGuid();
	public string EmailAddress { get; set; } = "";
	public Guid OwnerUserId { get; set; }
	public string ImapHost { get; set; } = "imap.gmail.com";
	public string EncryptedPassword { get; set; } = "";
	public bool IsActive { get; set; } = true;
	public DateTime? LastFetchedAt { get; set; }
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public UserEntity Owner { get; set; } = null!;
	public List<UserEmailAccountAccessEntity> Accesses { get; set; } = new();
}
