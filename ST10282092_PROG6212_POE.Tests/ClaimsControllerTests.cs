using System.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ST10282092_PROG6212_POE.Data;
using ST10282092_PROG6212_POE.Models;

namespace ST10282092_PROG6212_POE.Tests
{
    public class ClaimsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ClaimsController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // --- LECTURER VIEW ---
        public async Task<IActionResult> Lecturer()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? userRole = HttpContext.Session.GetString("UserRole");

            if (userId == null || userRole != "Lecturer") return RedirectToAction("Login", "Account");

            var user = await _context.Users.FindAsync(userId);

            Debug.Assert(user != null, nameof(user) + " != null");
            var viewModel = new LecturerViewModel
            {
                CurrentUser = user,
                ClaimHistory = await _context.Claims.Where(c => c.UserId == userId).ToListAsync(),
                NewClaim = new Claim
                {
                    UserId = userId.Value,
                    HourlyRate = user.HourlyRate
                }
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitClaim(Claim newClaim, IFormFile? supportingDocument)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return RedirectToAction("Login", "Account");

            newClaim.HourlyRate = user.HourlyRate;
            newClaim.UserId = user.Id;

            if (newClaim.HoursWorked > 180)
            {
                ModelState.AddModelError("NewClaim.HoursWorked", "Hours cannot exceed 180 per month.");
                return await ReloadLecturerView(user, newClaim);
            }

            if (supportingDocument != null && supportingDocument.Length > 0)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(supportingDocument.FileName);
                var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", fileName);

                var directoryName = Path.GetDirectoryName(filePath);
                if (directoryName != null) Directory.CreateDirectory(directoryName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await supportingDocument.CopyToAsync(stream);
                }
                newClaim.SupportingDocumentPath = fileName;
            }

            newClaim.DateSubmitted = DateTime.Now;
            newClaim.Status = "Pending Verification";

            _context.Claims.Add(newClaim);
            await _context.SaveChangesAsync();

            return RedirectToAction("Lecturer");
        }

        // --- COORDINATOR & MANAGER (Session Protected) ---
        public async Task<IActionResult> Coordinator()
        {
            if (HttpContext.Session.GetString("UserRole") != "Programme Coordinator")
                return RedirectToAction("Login", "Account");

            var claims = await _context.Claims
                .Include(c => c.User)
                .Where(c => c.Status == "Pending Verification")
                .ToListAsync();

            return View(claims);
        }

        public async Task<IActionResult> Manager()
        {
            if (HttpContext.Session.GetString("UserRole") != "Academic Manager")
                return RedirectToAction("Login", "Account");

            var claims = await _context.Claims
                .Include(c => c.User)
                .Where(c => c.Status == "Verified")
                .ToListAsync();

            return View(claims);
        }

        [HttpPost]
        public async Task<IActionResult> VerifyClaim(int claimId, int userId)
        {
            var claim = await _context.Claims.FindAsync(claimId);
            if (claim == null) return NotFound();

            claim.Status = "Verified";
            claim.UserId = userId;
            await _context.SaveChangesAsync();

            return RedirectToAction("Coordinator");
        }

        [HttpPost]
        public async Task<IActionResult> ApproveClaim(int claimId, int userId)
        {
            var claim = await _context.Claims.FindAsync(claimId);
            if (claim == null) return NotFound();

            claim.Status = "Approved";
            claim.UserId = userId;
            await _context.SaveChangesAsync();

            return RedirectToAction("Manager");
        }

        private async Task<IActionResult> ReloadLecturerView(User user, Claim claim)
        {
            var viewModel = new LecturerViewModel
            {
                CurrentUser = user,
                ClaimHistory = await _context.Claims.Where(c => c.UserId == user.Id).ToListAsync(),
                NewClaim = claim
            };
            return View("Lecturer", viewModel);
        }
    }
}