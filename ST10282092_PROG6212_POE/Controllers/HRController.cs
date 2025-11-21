using Microsoft.AspNetCore.Mvc;
using ST10282092_PROG6212_POE.Data;
using ST10282092_PROG6212_POE.Models;
using System.Text;

namespace ST10282092_PROG6212_POE.Controllers
{
    public class HrController : Controller
    {
        private readonly AppDbContext _context;

        public HrController(AppDbContext context)
        {
            _context = context;
        }
        // Check if user is HR
        private bool IsAuthorized() => HttpContext.Session.GetString("UserRole") == "HR";

        public IActionResult Dashboard()
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Account");

            var users = _context.Users.ToList();
            return View("Dashboard", users);
        }

        // Create New User (Lecturer, Admin, etc.)
        [HttpPost]
        public IActionResult AddUser(User user)
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Account");

            _context.Users.Add(user);
            _context.SaveChanges();
            return RedirectToAction("Dashboard");
        }

        // Update User Information
        [HttpPost]
        public IActionResult UpdateUser(User user)
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Account");

            var existingUser = _context.Users.Find(user.Id);
            if (existingUser == null) return RedirectToAction("Dashboard");
            existingUser.Name = user.Name;
            existingUser.Surname = user.Surname;
            existingUser.Email = user.Email;
            existingUser.Password = user.Password;
            existingUser.Role = user.Role;
            existingUser.HourlyRate = user.HourlyRate;

            _context.SaveChanges();
            return RedirectToAction("Dashboard");
        }

        // Generate Report (Simple Invoice Generation)
        public IActionResult GenerateReport()
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Account");

            var approvedClaims = _context.Claims
                .Where(c => c.Status == "Approved")
                .Select(c => new
                {
                    c.User.Name,
                    c.User.Surname,
                    c.HoursWorked,
                    c.HourlyRate,
                    Total = c.HoursWorked * c.HourlyRate
                }).ToList();

            var sb = new StringBuilder();
            sb.AppendLine("HR PAYROLL REPORT - APPROVED CLAIMS");
            sb.AppendLine("--------------------------------------------------");
            foreach (var item in approvedClaims)
            {
                sb.AppendLine($"Lecturer: {item.Name} {item.Surname}");
                sb.AppendLine($"Hours: {item.HoursWorked} | Rate: {item.HourlyRate:C}");
                sb.AppendLine($"Total Payout: {item.Total:C}");
                sb.AppendLine("--------------------------------------------------");
            }

            return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/plain", "Payroll_Report.txt");
        }
    }
}