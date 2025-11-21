using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ST10282092_PROG6212_POE.Data;
using ST10282092_PROG6212_POE.Models;

namespace ST10282092_PROG6212_POE.Controllers
{
    public class ClaimsController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        : Controller
    {
        // --- LECTURER VIEW ---
        public async Task<IActionResult> Lecturer()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? userRole = HttpContext.Session.GetString("UserRole");

            if (userId == null || userRole != "Lecturer") return RedirectToAction("Login", "Account");

            var user = await context.Users.FindAsync(userId);

            var viewModel = new LecturerViewModel
            {
                CurrentUser = user,
                ClaimHistory = await context.Claims.Where(c => c.UserId == userId).OrderByDescending(c => c.DateSubmitted).ToListAsync(),
                NewClaim = new Claim
                {
                    UserId = userId.Value,
                    HourlyRate = user.HourlyRate // AUTOMATION: Auto-pull Rate
                }
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitClaim(Claim newClaim, IFormFile? supportingDocument)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            var user = await context.Users.FindAsync(userId);
            if (user == null) return RedirectToAction("Login", "Account");

            // AUTOMATION: Force use of DB rate
            newClaim.HourlyRate = user.HourlyRate;
            newClaim.UserId = user.Id;

            // AUTOMATION: Validation Check
            if (newClaim.HoursWorked > 180)
            {
                ModelState.AddModelError("NewClaim.HoursWorked", "Hours cannot exceed 180 per month.");
                return await ReloadLecturerView(user, newClaim);
            }

            if (supportingDocument != null && supportingDocument.Length > 0)
            {
                // File validation (Size & Type)
                var allowedExtensions = new[] { ".pdf", ".docx", ".xlsx" };
                var ext = Path.GetExtension(supportingDocument.FileName).ToLowerInvariant();
                if (supportingDocument.Length > 5 * 1024 * 1024 || !allowedExtensions.Contains(ext))
                {
                    ModelState.AddModelError("NewClaim.SupportingDocumentPath", "Invalid file. Max 5MB, PDF/Word/Excel only.");
                    return await ReloadLecturerView(user, newClaim);
                }

                var fileName = Guid.NewGuid() + ext;
                var filePath = Path.Combine(webHostEnvironment.WebRootPath, "uploads", fileName);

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

            context.Claims.Add(newClaim);
            await context.SaveChangesAsync();

            return RedirectToAction("Lecturer");
        }

        // --- COORDINATOR VIEW ---
        public async Task<IActionResult> Coordinator()
        {
            if (HttpContext.Session.GetString("UserRole") != "Programme Coordinator")
                return RedirectToAction("Login", "Account");

            var claims = await context.Claims
                .Include(c => c.User)
                .Where(c => c.Status == "Pending Verification")
                .OrderBy(c => c.DateSubmitted)
                .ToListAsync();

            return View(claims);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyClaim(int id)
        {
            if (HttpContext.Session.GetString("UserRole") != "Programme Coordinator") return RedirectToAction("Login", "Account");

            var claim = await context.Claims.FindAsync(id);
            if (claim != null)
            {
                claim.Status = "Verified"; // AUTOMATION: Moves to Manager Queue
                await context.SaveChangesAsync();
            }
            return RedirectToAction("Coordinator");
        }

        // --- MANAGER VIEW ---
        public async Task<IActionResult> Manager()
        {
            if (HttpContext.Session.GetString("UserRole") != "Academic Manager")
                return RedirectToAction("Login", "Account");

            var userId = HttpContext.Session.GetInt32("UserId");
            var user = await context.Users.FindAsync(userId);
            if (user == null) return RedirectToAction("Login", "Account");

            var claims = await context.Claims
                .Include(c => c.User)
                .Where(c => c.Status == "Verified")
                .OrderBy(c => c.DateSubmitted)
                .ToListAsync();

            var vm = new ManagerViewModel { CurrentUser = user, VerifiedClaims = claims };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveClaim(int id)
        {
            if (HttpContext.Session.GetString("UserRole") != "Academic Manager") return RedirectToAction("Login", "Account");

            var claim = await context.Claims.FindAsync(id);
            if (claim != null)
            {
                claim.Status = "Approved";
                await context.SaveChangesAsync();
            }
            return RedirectToAction("Manager");
        }

        // --- SHARED REJECT ACTION ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectClaim(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Programme Coordinator" && role != "Academic Manager") return RedirectToAction("Login", "Account");

            var claim = await context.Claims.FindAsync(id);
            if (claim != null)
            {
                claim.Status = "Rejected";
                await context.SaveChangesAsync();
            }

            return role == "Programme Coordinator" ? RedirectToAction("Coordinator") : RedirectToAction("Manager");
        }

        private async Task<IActionResult> ReloadLecturerView(User user, Claim claim)
        {
            var viewModel = new LecturerViewModel
            {
                CurrentUser = user,
                ClaimHistory = await context.Claims.Where(c => c.UserId == user.Id).ToListAsync(),
                NewClaim = claim
            };
            return View("Lecturer", viewModel);
        }
    }
}