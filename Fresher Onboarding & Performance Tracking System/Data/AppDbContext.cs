using Fresher_Onboarding___Performance_Tracking_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Fresher_Onboarding___Performance_Tracking_System.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<Training> Trainings { get; set; }
        public DbSet<Assessment> Assessments { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<WFHRequest> WFHRequestss { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Training>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(t => t.MentorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Assessment>()
                .HasOne<User>() 
                .WithMany()
                .HasForeignKey(a => a.SubmittedById)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WFHRequest>()
                .HasOne<User>() 
                .WithMany()
                .HasForeignKey(w => w.ApproverId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }
}
