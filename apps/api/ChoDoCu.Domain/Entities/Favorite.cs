
namespace ChoDoCu.Domain.Entities;

public class Favorite
{
    public int UserId { get; set; }

    public int ListingId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Listing Listing { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}