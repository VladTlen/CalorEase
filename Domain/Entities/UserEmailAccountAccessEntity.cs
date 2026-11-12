using Domain.Enums;

namespace Domain.Entities;

public class UserEmailAccountAccessEntity
{
	public Guid UserId { get; set; }
	public Guid EmailAccountId { get; set; }
	public AccessRole Role { get; set; } = AccessRole.Member;
	public UserEntity User { get; set; } = null!;
	public EmailAccountEntity EmailAccount { get; set; } = null!;
}
