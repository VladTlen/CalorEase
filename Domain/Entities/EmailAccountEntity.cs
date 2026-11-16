using Domain.Enums;

namespace Domain.Entities;

public class EmailAccountEntity
{
	public Guid Id { get; set; } = Guid.NewGuid();
	public string EmailAddress { get; set; } = "";
	public Guid OwnerUserId { get; set; }
	public Guid? GroupId { get; set; }
	public GroupEntity? Group { get; set; }
	public string ImapHost { get; set; } = "imap.gmail.com";
	public EmailProvider Provider { get; set; } = EmailProvider.Google;
	public EmailAuthType AuthType { get; set; } = EmailAuthType.AppPassword;
	public string EncryptedPassword { get; set; } = "";
	public string? EncryptedRefreshToken { get; set; }
	public string? OAuthScopes { get; set; }
	public DateTime? OAuthTokenExpiresAt { get; set; }
	public string? OAuthLastError { get; set; }
	public bool IsActive { get; set; } = true;
	public DateTime? LastFetchedAt { get; set; }
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public UserEntity Owner { get; set; } = null!;
	public List<UserEmailAccountAccessEntity> Accesses { get; set; } = new();
}
