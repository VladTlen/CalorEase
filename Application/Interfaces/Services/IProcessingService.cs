namespace Application.Interfaces.Services;

public interface IProcessingService
{
	Task ProcessAsync(CancellationToken ct = default);
	Task RematchAsync(CancellationToken ct = default);
}
