using ST10282092_PROG6212_POE.Models;

namespace ST10282092_PROG6212_POE.Data
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext context)
        {
            if (context.Users.Any()) return;
            context.Users.AddRange(
                new User { Name = "Admin", Surname = "HR", Email = "hr@app.com", Password = "admin", Role = Roles.Hr, HourlyRate = 0 },
                new User { Name = "Alex", Surname = "Lecturer", Email = "alex@app.com", Password = "123", Role = Roles.Lecturer, HourlyRate = 500 }
            );
            context.SaveChanges();
        }
    }
}
