using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChoDoCu.Infrastructure.Persistence.Entities;

[Table("conversations")]
[Index("ListingId", "BuyerId", Name = "UQ__conversa__B2750060ADA15E89", IsUnique = true)]
public partial class Conversation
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

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("Conversations")]
    public virtual User Buyer { get; set; } = null!;

    [ForeignKey("ListingId, SellerId")]
    [InverseProperty("Conversations")]
    public virtual Listing Listing { get; set; } = null!;

    [InverseProperty("Conversation")]
    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
}
