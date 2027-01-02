
namespace ChoDoCu.Domain.Entities;

public class Report
{
    public int Id { get; set; }

    public int ReporterId { get; set; }

    public int ListingId { get; set; }

    public string Reason { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual Listing Listing { get; set; } = null!;

    public virtual User Reporter { get; set; } = null!;
}