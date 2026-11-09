using Application.DTOs;
using Application.Interfaces.Services;
using FuzzySharp;

namespace Products;

//ONLY FOR TEST
public class ProductMatcherOld : IProductMatcherOld
{
	private readonly List<string> _referenceNames;
	public readonly int MinSimilarity;

	public ProductMatcherOld(IEnumerable<string> referenceNames, int minSimilarity = 65)
	{
		_referenceNames = referenceNames.ToList();
		MinSimilarity = minSimilarity;
	}

	public MatchResult MatchAsync(string input)
	{
		if (string.IsNullOrWhiteSpace(input) || _referenceNames.Count == 0)
			return new MatchResult { BestMatch = null, Score = 0 };

		var results = _referenceNames
			.Select(refName => new { Name = refName, Score = Fuzz.TokenSortRatio(input, refName) })
			.OrderByDescending(x => x.Score)
			.ToList();

		var best = results.FirstOrDefault();
		if (best == null || best.Score < MinSimilarity)
			return new MatchResult { BestMatch = null, Score = 0 };

		return new MatchResult { BestMatch = best.Name, Score = best.Score };
	}
}