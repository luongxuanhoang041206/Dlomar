using System;
using System.Collections.Generic;
using ChoDoCu.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChoDoCu.Infrastructure.Persistence;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BoostPackage> BoostPackages { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Conversation> Conversations { get; set; }

    public virtual DbSet<Favorite> Favorites { get; set; }

    public virtual DbSet<Listing> Listings { get; set; }

    public virtual DbSet<ListingBoost> ListingBoosts { get; set; }

    public virtual DbSet<ListingImage> ListingImages { get; set; }

    public virtual DbSet<ListingReviewsLog> ListingReviewsLogs { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderHistory> OrderHistories { get; set; }

    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BoostPackage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__boost_pa__3213E83FD3F37AFE");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__categori__3213E83FBC28580B");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent).HasConstraintName("FK__categorie__paren__6477ECF3");
        });

        modelBuilder.Entity<Conversation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__conversa__3213E83F637A2499");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Buyer).WithMany(p => p.Conversations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__conversat__buyer__01142BA1");

            entity.HasOne(d => d.Listing).WithMany(p => p.Conversations)
                .HasPrincipalKey(p => new { p.Id, p.SellerId })
                .HasForeignKey(d => new { d.ListingId, d.SellerId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__conversations__02FC7413");
        });

        modelBuilder.Entity<Favorite>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.ListingId }).HasName("PK__favorite__E123B6785E1138A4");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Listing).WithMany(p => p.Favorites)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__favorites__listi__7C4F7684");

            entity.HasOne(d => d.User).WithMany(p => p.Favorites)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__favorites__user___7B5B524B");
        });

        modelBuilder.Entity<Listing>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__listings__3213E83FDA5CEFEB");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Status).HasDefaultValue("pending");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Category).WithMany(p => p.Listings)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__listings__catego__693CA210");

            entity.HasOne(d => d.Seller).WithMany(p => p.Listings)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__listings__seller__68487DD7");
        });

        modelBuilder.Entity<ListingBoost>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__listing___3213E83FFAAE1529");

            entity.HasOne(d => d.Listing).WithMany(p => p.ListingBoosts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__listing_b__listi__245D67DE");

            entity.HasOne(d => d.Package).WithMany(p => p.ListingBoosts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__listing_b__packa__25518C17");
        });

        modelBuilder.Entity<ListingImage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__listing___3213E83F5D686801");

            entity.HasOne(d => d.Listing).WithMany(p => p.ListingImages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__listing_i__listi__71D1E811");
        });

        modelBuilder.Entity<ListingReviewsLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__listing___3213E83F9BD44D10");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Admin).WithMany(p => p.ListingReviewsLogs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__listing_r__admin__76969D2E");

            entity.HasOne(d => d.Listing).WithMany(p => p.ListingReviewsLogs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__listing_r__listi__75A278F5");
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__messages__3213E83FA580DE98");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Conversation).WithMany(p => p.Messages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__messages__conver__06CD04F7");

            entity.HasOne(d => d.Sender).WithMany(p => p.Messages)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__messages__sender__07C12930");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__notifica__3213E83FBB634AC0");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Listing).WithMany(p => p.Notifications).HasConstraintName("FK__notificat__listi__31B762FC");

            entity.HasOne(d => d.Order).WithMany(p => p.Notifications).HasConstraintName("FK__notificat__order__30C33EC3");

            entity.HasOne(d => d.User).WithMany(p => p.Notifications)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__notificat__user___2FCF1A8A");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__orders__3213E83FA8A69D68");

            entity.HasIndex(e => e.ListingId, "ux_orders_active")
                .IsUnique()
                .HasFilter("([status] IN ('confirmed', 'shipping', 'completed'))");

            entity.HasIndex(e => new { e.ListingId, e.BuyerId }, "ux_orders_pending")
                .IsUnique()
                .HasFilter("([status]='pending')");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Status).HasDefaultValue("pending");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Buyer).WithMany(p => p.Orders)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__orders__buyer_id__0B91BA14");

            entity.HasOne(d => d.Listing).WithMany(p => p.Orders)
                .HasPrincipalKey(p => new { p.Id, p.SellerId })
                .HasForeignKey(d => new { d.ListingId, d.SellerId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__orders__114A936A");
        });

        modelBuilder.Entity<OrderHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__order_hi__3213E83F0E72AAE3");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.ChangedByNavigation).WithMany(p => p.OrderHistories).HasConstraintName("FK__order_his__chang__17036CC0");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderHistories)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__order_his__order__160F4887");
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__reports__3213E83FB265601C");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Status).HasDefaultValue("open");

            entity.HasOne(d => d.Listing).WithMany(p => p.Reports)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__reports__listing__2A164134");

            entity.HasOne(d => d.Reporter).WithMany(p => p.Reports)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__reports__reporte__29221CFB");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__reviews__4659622977B626AA");

            entity.Property(e => e.OrderId).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Order).WithOne(p => p.Review)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__reviews__order_i__1AD3FDA4");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__users__3213E83F30F0999D");

            entity.HasIndex(e => e.Phone, "ux_users_phone")
                .IsUnique()
                .HasFilter("([phone] IS NOT NULL)");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Role).HasDefaultValue("member");
            entity.Property(e => e.Status).HasDefaultValue("active");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
