using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ST10282092_PROG6212_POE.Models;

namespace ST10282092_PROG6212_POE.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction("Login", "Account");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Privacy()
        {
            throw new NotImplementedException();
        }
    }
}

