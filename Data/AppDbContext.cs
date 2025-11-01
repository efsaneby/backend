using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<WorkEntry> WorkEntries { get; set; }
        public DbSet<TruckStaySegment> TruckStaySegments { get; set; }
        public DbSet<SalaryScaleEntry> SalaryScaleEntries { get; set; }
        public DbSet<DeductionRule> DeductionRules { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TruckStaySegment>()
              .HasOne(s => s.User)
              .WithMany(u => u.TruckStaySegments)
              .HasForeignKey(s => s.UserId)
              .OnDelete(DeleteBehavior.Restrict); // ✅ artık çakışma olmaz


        }
    }
}
