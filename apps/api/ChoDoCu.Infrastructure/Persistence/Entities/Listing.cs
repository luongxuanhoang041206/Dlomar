using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChoDoCu.Infrastructure.Persistence.Entities;

[Table("listings")]
[Index("Status", "CategoryId", "CreatedAt", Name = "ix_listings_browse", IsDescending = new[] { false, false, true })]
[Index("SellerId", Name = "ix_listings_seller")]
[Index("Id", "SellerId", Name = "uq_listing_seller", IsUnique = true)]
public partial class Listing
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("seller_id")]
    public int SellerId { get; set; }

    [Column("category_id")]
    public int CategoryId { get; set; }

    [Column("title")]
    [StringLength(150)]
    public string Title { get; set; } = null!;

    [Column("description")]
    public string Description { get; set; } = null!;

    [Column("price")]
    public long Price { get; set; }

    [Column("item_condition")]
    [StringLength(10)]
    [Unicode(false)]
    public string ItemCondition { get; set; } = null!;

    [Column("province")]
    [StringLength(100)]
    public string Province { get; set; } = null!;

    [Column("status")]
    [StringLength(10)]
    [Unicode(false)]
    public string Status { get; set; } = null!;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("Listings")]
    public virtual Category Category { get; set; } = null!;

    [InverseProperty("Listing")]
    public virtual ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();

    [InverseProperty("Listing")]
    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    [InverseProperty("Listing")]
    public virtual ICollection<ListingBoost> ListingBoosts { get; set; } = new List<ListingBoost>();

    [InverseProperty("Listing")]
    public virtual ICollection<ListingImage> ListingImages { get; set; } = new List<ListingImage>();

    [InverseProperty("Listing")]
    public virtual ICollection<ListingReviewsLog> ListingReviewsLogs { get; set; } = new List<ListingReviewsLog>();

    [InverseProperty("Listing")]
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    [InverseProperty("Listing")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    [InverseProperty("Listing")]
    public virtual ICollection<Report> Reports { get; set; } = new List<Report>();

    [ForeignKey("SellerId")]
    [InverseProperty("Listings")]
    public virtual User Seller { get; set; } = null!;
}
