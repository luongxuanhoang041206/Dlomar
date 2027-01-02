
namespace ChoDoCu.Domain.Entities;

public class Category
{
    public int Id { get; set; }

    public int? ParentId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Category> InverseParent { get; set; } = new List<Category>();

    public virtual ICollection<Listing> Listings { get; set; } = new List<Listing>();

    public virtual Category? Parent { get; set; }
}