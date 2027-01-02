using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ChoDoCu.Infrastructure.Persistence.Entities;

[Table("boost_packages")]
public partial class BoostPackage
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [StringLength(100)]
    public string Name { get; set; } = null!;

    [Column("days")]
    public int Days { get; set; }

    [Column("price")]
    public long Price { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }

    [InverseProperty("Package")]
    public virtual ICollection<ListingBoost> ListingBoosts { get; set; } = new List<ListingBoost>();
}
