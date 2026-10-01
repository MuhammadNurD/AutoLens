using CarAggregator.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CarAggregator.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Listing> Listings => Set<Listing>();
    public DbSet<Source> Sources => Set<Source>();
    public DbSet<Dealer> Dealers => Set<Dealer>();
    public DbSet<PriceHistory> PriceHistory => Set<PriceHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.Property(v => v.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(v => v.Make).HasMaxLength(80);
            entity.Property(v => v.Model).HasMaxLength(80);
            entity.Property(v => v.Variant).HasMaxLength(120);
            entity.Property(v => v.Vin).HasMaxLength(17);
            entity.HasIndex(v => v.Vin);
            entity.HasIndex(v => new { v.Make, v.Model, v.Year });
        });

        modelBuilder.Entity<Source>(entity =>
        {
            entity.Property(s => s.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(s => s.Name).HasMaxLength(120);
            entity.HasIndex(s => s.Name).IsUnique();
        });

        modelBuilder.Entity<Dealer>(entity =>
        {
            entity.Property(d => d.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(d => d.Name).HasMaxLength(160);
        });

        modelBuilder.Entity<Listing>(entity =>
        {
            entity.Property(l => l.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(l => l.Price).HasPrecision(12, 2);
            entity.Property(l => l.PreviousPrice).HasPrecision(12, 2);
            entity.Property(l => l.SourceListingId).HasMaxLength(120);
            entity.HasIndex(l => new { l.SourceId, l.SourceListingId }).IsUnique();
            entity.HasIndex(l => l.Price);
            entity.HasOne(l => l.Vehicle).WithMany(v => v.Listings).HasForeignKey(l => l.VehicleId);
            entity.HasOne(l => l.Source).WithMany(s => s.Listings).HasForeignKey(l => l.SourceId);
            entity.HasOne(l => l.Dealer).WithMany(d => d.Listings).HasForeignKey(l => l.DealerId);
        });

        modelBuilder.Entity<PriceHistory>(entity =>
        {
            entity.ToTable("price_history");
            entity.Property(p => p.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(p => p.Price).HasPrecision(12, 2);
            entity.HasIndex(p => new { p.ListingId, p.RecordedAt });
            entity.HasOne(p => p.Listing).WithMany(l => l.PriceHistory).HasForeignKey(p => p.ListingId);
        });
    }
}
