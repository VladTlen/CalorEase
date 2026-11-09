using Application.DTOs;

namespace Application.Interfaces.Services;

public interface IProductMatcher
{
	Task<ProductMatchResult> MatchAsync(string input, CancellationToken ct = default);
}
