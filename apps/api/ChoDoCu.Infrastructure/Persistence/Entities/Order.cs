using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChoDoCu.Infrastructure.Persistence.Entities;

[Table("orders")]
[Index("BuyerId", "CreatedAt", Name = "ix_orders_buyer", IsDescending = new[] { false, true })]
[Index("SellerId", "CreatedAt", Name = "ix_orders_seller", IsDescending = new[] { false, true })]
public partial class Order
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("listing_id")]
    public int ListingId { get; set; }

    [Column("seller_id")]
    public int SellerId { get; set; }

    [Column("buyer_id")]
    public int BuyerId { get; set; }

    [Column("price")]
    public long Price { get; set; }

    [Column("receiver_name")]
    [StringLength(100)]
    public string ReceiverName { get; set; } = null!;

    [Column("receiver_phone")]
    [StringLength(15)]
    [Unicode(false)]
    public string ReceiverPhone { get; set; } = null!;

    [Column("receiver_address")]
    [StringLength(300)]
    public string ReceiverAddress { get; set; } = null!;

    [Column("carrier")]
    [StringLength(50)]
    public string? Carrier { get; set; }

    [Column("tracking_code")]
    [StringLength(50)]
    [Unicode(false)]
    public string? TrackingCode { get; set; }

    [Column("status")]
    [StringLength(12)]
    [Unicode(false)]
    public string Status { get; set; } = null!;

    [Column("cancel_reason")]
    [StringLength(300)]
    public string? CancelReason { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("Orders")]
    public virtual User Buyer { get; set; } = null!;

    [ForeignKey("ListingId, SellerId")]
    [InverseProperty("Orders")]
    public virtual Listing Listing { get; set; } = null!;

    [InverseProperty("Order")]
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    [InverseProperty("Order")]
    public virtual ICollection<OrderHistory> OrderHistories { get; set; } = new List<OrderHistory>();

    [InverseProperty("Order")]
    public virtual Review? Review { get; set; }
}
