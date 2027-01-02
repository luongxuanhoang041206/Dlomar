using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChoDoCu.Infrastructure.Persistence.Entities;

[Table("notifications")]
[Index("UserId", "IsRead", "CreatedAt", Name = "ix_notifications_user", IsDescending = new[] { false, false, true })]
public partial class Notification
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }

    [Column("content")]
    [StringLength(500)]
    public string Content { get; set; } = null!;

    [Column("order_id")]
    public int? OrderId { get; set; }

    [Column("listing_id")]
    public int? ListingId { get; set; }

    [Column("is_read")]
    public bool IsRead { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("ListingId")]
    [InverseProperty("Notifications")]
    public virtual Listing? Listing { get; set; }

    [ForeignKey("OrderId")]
    [InverseProperty("Notifications")]
    public virtual Order? Order { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("Notifications")]
    public virtual User User { get; set; } = null!;
}
