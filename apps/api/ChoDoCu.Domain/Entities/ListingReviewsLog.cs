
namespace ChoDoCu.Domain.Entities;

public class ListingReviewsLog
{
    public int Id { get; set; }

    public int ListingId { get; set; }

    public int AdminId { get; set; }

    public string Decision { get; set; } = null!;

    public string? Reason { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User Admin { get; set; } = null!;

    public virtual Listing Listing { get; set; } = null!;
}