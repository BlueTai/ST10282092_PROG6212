using Microsoft.AspNetCore.Mvc;
using ST10282092_PROG6212_POE.Data;

namespace ST10282092_PROG6212_POE.Controllers
{
    public class AccountController(AppDbContext context) : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = context.Users.FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user != null)
            {
                // Set Session Variables
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserRole", user.Role!);
                HttpContext.Session.SetString("UserName", user.Name!);

                // Redirect based on Role
                return user.Role switch
                {
                    "HR" => RedirectToAction("Dashboard", "Hr"),
                    "Lecturer" => RedirectToAction("Lecturer", "Claims"),
                    "Programme Coordinator" => RedirectToAction("Coordinator", "Claims"),
                    "Academic Manager" => RedirectToAction("Manager", "Claims"),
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
