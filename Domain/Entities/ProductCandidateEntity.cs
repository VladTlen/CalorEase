using Domain.Enums;

namespace Domain.Entities;

public class ProductCandidateEntity
{
	public Guid Id { get; set; } = Guid.NewGuid();
	public string NormalizedName { get; set; } = "";
	public string RawName { get; set; } = "";
	public ProductCandidateStatus Status { get; set; } = ProductCandidateStatus.Pending;
	public Guid? ProductId { get; set; }
	public ProductEntity? Product { get; set; }
	public int Occurrences { get; set; }
	public DateTime FirstSeenAt { get; set; } = DateTime.UtcNow;
	public DateTime LastSeenAt { get; set; } = DateTime.UtcNow;
	public int Attempts { get; set; }
	public string? LastError { get; set; }
	public string? SourceUrl { get; set; }
	public string? LookupModel { get; set; }
	public double? Confidence { get; set; }
	public DateTime? FilledAt { get; set; }
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
