
namespace ChoDoCu.Domain.Entities;

public class ListingBoost
{
    public int Id { get; set; }

    public int ListingId { get; set; }

    public int PackageId { get; set; }

    public long PricePaid { get; set; }

    public DateTime StartsAt { get; set; }

    public DateTime EndsAt { get; set; }

    public virtual Listing Listing { get; set; } = null!;

    public virtual BoostPackage Package { get; set; } = null!;
}