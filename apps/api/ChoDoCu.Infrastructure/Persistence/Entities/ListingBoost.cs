using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChoDoCu.Infrastructure.Persistence.Entities;

[Table("listing_boosts")]
[Index("ListingId", "EndsAt", Name = "ix_boosts_time")]
public partial class ListingBoost
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("listing_id")]
    public int ListingId { get; set; }

    [Column("package_id")]
    public int PackageId { get; set; }

    [Column("price_paid")]
    public long PricePaid { get; set; }

    [Column("starts_at")]
    public DateTime StartsAt { get; set; }

    [Column("ends_at")]
    public DateTime EndsAt { get; set; }

    [ForeignKey("ListingId")]
    [InverseProperty("ListingBoosts")]
    public virtual Listing Listing { get; set; } = null!;

    [ForeignKey("PackageId")]
    [InverseProperty("ListingBoosts")]
    public virtual BoostPackage Package { get; set; } = null!;
}
