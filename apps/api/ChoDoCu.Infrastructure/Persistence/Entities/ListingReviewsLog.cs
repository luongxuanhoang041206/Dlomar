using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChoDoCu.Infrastructure.Persistence.Entities;

[Table("listing_reviews_log")]
public partial class ListingReviewsLog
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("listing_id")]
    public int ListingId { get; set; }

    [Column("admin_id")]
    public int AdminId { get; set; }

    [Column("decision")]
    [StringLength(10)]
    [Unicode(false)]
    public string Decision { get; set; } = null!;

    [Column("reason")]
    [StringLength(500)]
    public string? Reason { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("AdminId")]
    [InverseProperty("ListingReviewsLogs")]
    public virtual User Admin { get; set; } = null!;

    [ForeignKey("ListingId")]
    [InverseProperty("ListingReviewsLogs")]
    public virtual Listing Listing { get; set; } = null!;
}
