using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChoDoCu.Infrastructure.Persistence.Entities;

[Table("reviews")]
public partial class Review
{
    [Key]
    [Column("order_id")]
    public int OrderId { get; set; }

    [Column("rating")]
    public byte Rating { get; set; }

    [Column("comment")]
    [StringLength(1000)]
    public string? Comment { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("OrderId")]
    [InverseProperty("Review")]
    public virtual Order Order { get; set; } = null!;
}
