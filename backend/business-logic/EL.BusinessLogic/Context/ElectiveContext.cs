using BusinessInterfaces.Data.Cohort;
using BusinessInterfaces.Data.Waitlist;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Context;

public class ElectiveContext(DbContextOptions<ElectiveContext> opt) : DbContext(opt)
{
    public DbSet<Cohort> Cohorts { get; set; }
    public DbSet<Waitlist> Waitlist { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Add Constraints and Relationships
        modelBuilder.Entity<Waitlist>()
            .HasMany(w => w.Entries)
            .WithOne()
            .HasForeignKey("WaitlistId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}