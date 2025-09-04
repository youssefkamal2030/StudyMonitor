using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StudyMonitor.Data.Models;

namespace StudyMonitor.Data
{
    public class StudyMonitorDbContext : DbContext
    {
        public DbSet<Files> Files { get; set; }
        public DbSet<Folders> Folders { get; set; }
        public DbSet<StudyDay> StudyDays { get; set; }
        public DbSet<Videos> Videos { get; set; }

        public StudyMonitorDbContext(DbContextOptions<StudyMonitorDbContext> options)
            : base(options) {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Example: configure relationships
            modelBuilder.Entity<Folders>()
                .HasMany(f => f.Files)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Folders>()
                .HasMany(f => f.Videos)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
