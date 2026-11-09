using Application.DTOs;

namespace Application.Interfaces.Services;

public interface IProductMatcherOld
{
	MatchResult MatchAsync(string input);
}
