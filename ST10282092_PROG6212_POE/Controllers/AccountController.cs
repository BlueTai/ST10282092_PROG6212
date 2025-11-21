using Microsoft.AspNetCore.Mvc;
using ST10282092_PROG6212_POE.Data;
using ST10282092_PROG6212_POE.Models;

namespace ST10282092_PROG6212_POE.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserRole", user.Role ?? string.Empty);
                HttpContext.Session.SetString("UserName", user.Name ?? string.Empty);

                return user.Role switch
                {
                    Roles.Hr => RedirectToAction("Dashboard", "Hr"),
                    Roles.Lecturer => RedirectToAction("Lecturer", "Claims"),
                    Roles.ProgrammeCoordinator => RedirectToAction("Coordinator", "Claims"),
                    Roles.AcademicManager => RedirectToAction("Manager", "Claims"),
                    _ => RedirectToAction("Login")
                };
            }

            ViewBag.Error = "Invalid Login Credentials";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}