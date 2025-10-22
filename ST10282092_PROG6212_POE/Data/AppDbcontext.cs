using Microsoft.EntityFrameworkCore;
using ST10282092_PROG6212_POE.Models;

namespace ST10282092_PROG6212_POE.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) 
            : base(options)
        {
        }

        public DbSet<Claim> Claims { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data for demo purposes
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Name = "Alex Green", Role = "Lecturer" },
                new User { Id = 2, Name = "Jane Doe", Role = "Lecturer" },
                new User { Id = 3, Name = "Coordinator Smith", Role = "Programme Coordinator" },
                new User { Id = 4, Name = "Manager Jones", Role = "Academic Manager" }
            );

            modelBuilder.Entity<Claim>().HasData(
                new Claim { Id = 1001, UserId = 1, Title = "April Tutoring Hours", HoursWorked = 20, HourlyRate = 50, Notes = "Includes extra session on the 15th.", SupportingDocumentPath = "timesheet_apr.pdf", Status = "Pending Verification", DateSubmitted = DateTime.Now.AddDays(-10) },
                new Claim { Id = 1002, UserId = 1, Title = "March Tutoring Hours", HoursWorked = 18, HourlyRate = 50, Notes = "", SupportingDocumentPath = "timesheet_mar.pdf", Status = "Approved", DateSubmitted = DateTime.Now.AddDays(-40) },
                new Claim { Id = 1003, UserId = 2, Title = "February Tutoring Hours", HoursWorked = 22, HourlyRate = 50, Notes = "Overtime hours approved.", SupportingDocumentPath = "timesheet_feb.pdf", Status = "Rejected", DateSubmitted = DateTime.Now.AddDays(-70) },
                new Claim { Id = 1004, UserId = 2, Title = "April Tutoring Hours", HoursWorked = 25, HourlyRate = 55, Notes = "", SupportingDocumentPath = "jane_doe_apr.pdf", Status = "Verified", DateSubmitted = DateTime.Now.AddDays(-12) }
            );
        }
    }
}