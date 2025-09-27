using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StudyMonitor.Data.Models;

namespace StudyMonitor.Data
{
    public class StudyMonitorDbContext : DbContext
    {
        public DbSet<FileItem> Files { get; set; }
        public DbSet<Folder> Folders { get; set; } 
        public DbSet<StudyDay> StudyDays { get; set; }
        public DbSet<Videos> Videos { get; set; }

        public StudyMonitorDbContext(DbContextOptions<StudyMonitorDbContext> options)
            : base(options) {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Folder>()
      .HasMany(f => f.Files)
      .WithOne(f => f.Folder)    
      .HasForeignKey(f => f.FolderId)
      .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Folder>()
                .HasMany(f => f.Videos)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);
          
             
        }
    }
}
