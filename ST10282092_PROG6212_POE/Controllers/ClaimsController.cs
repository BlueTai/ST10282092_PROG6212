﻿﻿﻿﻿﻿using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ST10282092_PROG6212_POE.Data;
using ST10282092_PROG6212_POE.Models;

namespace ST10282092_PROG6212_POE.Controllers
{
    public class ClaimsController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        : Controller
    {
        // --- Lecturer ---
        public async Task<IActionResult> Lecturer(int userId = 1)
        {
            var user = await context.Users.FindAsync(userId);
            if (user == null || user.Role != "Lecturer")
            {
                return NotFound("Lecturer not found.");
            }

            var viewModel = new LecturerViewModel
            {
                CurrentUser = user,
                ClaimHistory = await context.Claims
                    .Where(c => c.UserId == userId)
                    .OrderByDescending(c => c.DateSubmitted)
                    .ToListAsync(),
                NewClaim = new Claim { UserId = userId }
            };

            ViewData["Users"] = await context.Users.ToListAsync();
            return View("Lecturer", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitClaim(Claim newClaim, IFormFile? supportingDocument)
        {
            if (!ModelState.IsValid)
            {
                return await ShowLecturerViewWithErrorAsync(newClaim);
            }

            if (supportingDocument is { Length: > 0 })
            {
                const long maxFileSize = 5 * 1024 * 1024; // 5 MB
                if (supportingDocument.Length > maxFileSize)
                {
                    ModelState.AddModelError("SupportingDocument", "File size exceeds the 5MB limit.");
                    return await ShowLecturerViewWithErrorAsync(newClaim);
                }

                var allowedExtensions = new[] { ".pdf", ".docx", ".xlsx" };
                var extension = Path.GetExtension(supportingDocument.FileName).ToLowerInvariant();
                if (string.IsNullOrEmpty(extension) || !allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("SupportingDocument", "Invalid file type. Only .pdf, .docx, and .xlsx are allowed.");
                    return await ShowLecturerViewWithErrorAsync(newClaim);
                }

                var fileName = $"{Guid.NewGuid()}{extension}";
                var uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, "uploads");
                var filePath = Path.Combine(uploadsFolder, fileName);
                
                Directory.CreateDirectory(uploadsFolder);

                await using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await supportingDocument.CopyToAsync(stream);
                }
                newClaim.SupportingDocumentPath = fileName;
            }

            newClaim.DateSubmitted = DateTime.Now;
            newClaim.Status = "Pending Verification";
            
            context.Claims.Add(newClaim);
            await context.SaveChangesAsync();

            return RedirectToAction("Lecturer", new { userId = newClaim.UserId });
        }
        
        // --- Programme Coordinator ---
        public async Task<IActionResult> Coordinator(int userId = 3)
        {
            var user = await context.Users.FindAsync(userId);
            if (user == null || user.Role != "Programme Coordinator")
            {
                return NotFound("Coordinator not found.");
            }

            var viewModel = new CoordinatorViewModel
            {
                CurrentUser = user,
                PendingVerificationClaims = await context.Claims
                    .Include(c => c.User)
                    .Where(c => c.Status == "Pending Verification")
                    .OrderBy(c => c.DateSubmitted)
                    .ToListAsync()
            };
            
            ViewData["Users"] = await context.Users.ToListAsync();
            return View("Coordinator", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyClaim(int id, int userId)
        {
            var claim = await context.Claims.FindAsync(id);
            if (claim != null)
            {
                claim.Status = "Verified";
                await context.SaveChangesAsync();
            }
            return RedirectToAction("Coordinator", new { userId });
        }
        
        // --- Academic Manager ---
        public async Task<IActionResult> Manager(int userId = 4)
        {
            var user = await context.Users.FindAsync(userId);
            if (user == null || user.Role != "Academic Manager")
            {
                return NotFound("Manager not found.");
            }
            
            var viewModel = new ManagerViewModel
            {
                CurrentUser = user,
                PendingApprovalClaims = await context.Claims
                    .Include(c => c.User)
                    .Where(c => c.Status == "Verified")
                    .OrderBy(c => c.DateSubmitted)
                    .ToListAsync()
            };
            
            ViewData["Users"] = await context.Users.ToListAsync();
            return View("Manager", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveClaim(int id, int userId)
        {
            var claim = await context.Claims.FindAsync(id);
            if (claim != null)
            {
                claim.Status = "Approved";
                await context.SaveChangesAsync();
            }
            return RedirectToAction("Manager", new { userId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectClaim(int id, int userId, string fromAction)
        {
            var claim = await context.Claims.FindAsync(id);
            if (claim != null)
            {
                claim.Status = "Rejected";
                await context.SaveChangesAsync();
            }
            
            return RedirectToAction(fromAction, new { userId });
        }

        private async Task<IActionResult> ShowLecturerViewWithErrorAsync(Claim newClaim)
        {
            var user = await context.Users.FindAsync(newClaim.UserId);
            if (user == null)
            {
                return NotFound("Associated user not found.");
            }

            var viewModel = new LecturerViewModel
            {
                CurrentUser = user,
                ClaimHistory = await context.Claims
                    .Where(c => c.UserId == newClaim.UserId)
                    .OrderByDescending(c => c.DateSubmitted)
                    .ToListAsync(),
                NewClaim = newClaim
            };
            
            ViewData["Users"] = await context.Users.ToListAsync();
            return View("Lecturer", viewModel);
        }
    }
}



