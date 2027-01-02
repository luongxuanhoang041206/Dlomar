
namespace ChoDoCu.Domain.Entities;

public class Conversation
{
    public int Id { get; set; }

    public int ListingId { get; set; }

    public int SellerId { get; set; }

    public int BuyerId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User Buyer { get; set; } = null!;

    public virtual Listing Listing { get; set; } = null!;

    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
}