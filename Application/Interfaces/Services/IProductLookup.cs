using Application.DTOs;

namespace Application.Interfaces.Services;

public interface IProductLookup
{
	Task<ProductLookupResult?> FindAsync(string rawName, CancellationToken ct = default);
}
