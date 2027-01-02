using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChoDoCu.Infrastructure.Persistence.Entities;

[PrimaryKey("UserId", "ListingId")]
[Table("favorites")]
public partial class Favorite
{
    [Key]
    [Column("user_id")]
    public int UserId { get; set; }

    [Key]
    [Column("listing_id")]
    public int ListingId { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("ListingId")]
    [InverseProperty("Favorites")]
    public virtual Listing Listing { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("Favorites")]
    public virtual User User { get; set; } = null!;
}
