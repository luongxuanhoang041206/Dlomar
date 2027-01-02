
namespace ChoDoCu.Domain.Entities;

public class Order
{
    public int Id { get; set; }

    public int ListingId { get; set; }

    public int SellerId { get; set; }

    public int BuyerId { get; set; }

    public long Price { get; set; }

    public string ReceiverName { get; set; } = null!;

    public string ReceiverPhone { get; set; } = null!;

    public string ReceiverAddress { get; set; } = null!;

    public string? Carrier { get; set; }

    public string? TrackingCode { get; set; }

    public string Status { get; set; } = null!;

    public string? CancelReason { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User Buyer { get; set; } = null!;

    public virtual Listing Listing { get; set; } = null!;

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<OrderHistory> OrderHistories { get; set; } = new List<OrderHistory>();

    public virtual Review? Review { get; set; }
}