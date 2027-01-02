
namespace ChoDoCu.Domain.Entities;

public class BoostPackage
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int Days { get; set; }

    public long Price { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<ListingBoost> ListingBoosts { get; set; } = new List<ListingBoost>();
}