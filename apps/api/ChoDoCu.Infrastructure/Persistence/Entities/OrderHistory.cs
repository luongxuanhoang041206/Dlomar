using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChoDoCu.Infrastructure.Persistence.Entities;

[Table("order_history")]
public partial class OrderHistory
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("order_id")]
    public int OrderId { get; set; }

    [Column("status")]
    [StringLength(12)]
    [Unicode(false)]
    public string Status { get; set; } = null!;

    [Column("changed_by")]
    public int? ChangedBy { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("ChangedBy")]
    [InverseProperty("OrderHistories")]
    public virtual User? ChangedByNavigation { get; set; }

    [ForeignKey("OrderId")]
    [InverseProperty("OrderHistories")]
    public virtual Order Order { get; set; } = null!;
}
