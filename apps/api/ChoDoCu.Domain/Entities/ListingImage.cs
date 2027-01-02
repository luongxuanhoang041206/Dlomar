
namespace ChoDoCu.Domain.Entities;

public class ListingImage
{
    public int Id { get; set; }

    public int ListingId { get; set; }

    public string Url { get; set; } = null!;

    public int SortOrder { get; set; }

    public virtual Listing Listing { get; set; } = null!;
}