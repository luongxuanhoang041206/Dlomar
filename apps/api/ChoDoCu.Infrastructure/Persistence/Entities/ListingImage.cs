using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChoDoCu.Infrastructure.Persistence.Entities;

[Table("listing_images")]
public partial class ListingImage
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("listing_id")]
    public int ListingId { get; set; }

    [Column("url")]
    [StringLength(500)]
    [Unicode(false)]
    public string Url { get; set; } = null!;

    [Column("sort_order")]
    public int SortOrder { get; set; }

    [ForeignKey("ListingId")]
    [InverseProperty("ListingImages")]
    public virtual Listing Listing { get; set; } = null!;
}
