using Domain.Entities;

namespace Application.Interfaces.Services;

public interface IEmailReceiverFactory
{
	IEmailReceiver Create(EmailAccountEntity account);
}
