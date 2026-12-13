using HospitalFundraising.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalFundraising.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Campaign> Campaigns { get; set; }
    public DbSet<Donor> Donors { get; set; }
    public DbSet<Donation> Donations { get; set; }

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Campaign>().Property(c => c.TargetAmount).HasColumnType("numeric(18,2)");
        b.Entity<Campaign>().Property(c => c.StartDate).HasColumnType("date");
        b.Entity<Campaign>().Property(c => c.EndDate).HasColumnType("date");
        b.Entity<Campaign>().HasIndex(c => c.Title).IsUnique();

        b.Entity<Donor>().HasIndex(d => d.Email).IsUnique();

        b.Entity<Donation>().Property(d => d.Amount).HasColumnType("numeric(18,2)");
        b.Entity<Donation>().Property(d => d.DonationDate).HasColumnType("date");
        b.Entity<Donation>().HasIndex(d => d.ReferenceNumber).IsUnique();

        b.Entity<Donation>().HasOne(d => d.Campaign).WithMany(c => c.Donations)
            .HasForeignKey(d => d.CampaignId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Donation>().HasOne(d => d.Donor).WithMany(d => d.Donations)
            .HasForeignKey(d => d.DonorId).OnDelete(DeleteBehavior.Restrict);
    }
}
