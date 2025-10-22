﻿using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using ST10282092_PROG6212_POE.Controllers;
using ST10282092_PROG6212_POE.Data;
using ST10282092_PROG6212_POE.Models;

namespace ST10282092_PROG6212_POE.Tests
{
    public class ClaimsControllerTests
    {
        private readonly DbContextOptions<AppDbContext> _dbOptions;
        private readonly Mock<IWebHostEnvironment> _mockWebHostEnvironment;

        public ClaimsControllerTests()
        {
            _dbOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TestClaimsDB")
                .Options;

            _mockWebHostEnvironment = new Mock<IWebHostEnvironment>();
            _mockWebHostEnvironment.Setup(m => m.WebRootPath).Returns(Directory.GetCurrentDirectory());
        }

        private AppDbContext CreateContext()
        {
            var context = new AppDbContext(_dbOptions);
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
            return context;
        }

        [Fact]
        public async Task SubmitClaim_WithLargeFile_ReturnsError()
        {
            // Arrange
            await using var context = CreateContext();
            var controller = new ClaimsController(context, _mockWebHostEnvironment.Object);
            var largeFile = new Mock<IFormFile>();
            largeFile.Setup(f => f.Length).Returns(6 * 1024 * 1024); // 6MB
            largeFile.Setup(f => f.FileName).Returns("largefile.pdf");

            var newClaim = new Claim { UserId = 1, Title = "Test", HoursWorked = 10, HourlyRate = 20 };

            // Act
            var result = await controller.SubmitClaim(newClaim, largeFile.Object);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.False(viewResult.ViewData.ModelState.IsValid);
            Assert.True(viewResult.ViewData.ModelState.ContainsKey("SupportingDocument"));
            Assert.Equal("File size exceeds the 5MB limit.", viewResult.ViewData.ModelState["SupportingDocument"]?.Errors[0].ErrorMessage);
        }

        [Fact]
        public async Task SubmitClaim_WithInvalidFileType_ReturnsError()
        {
            // Arrange
            await using var context = CreateContext();
            var controller = new ClaimsController(context, _mockWebHostEnvironment.Object);
            var invalidFile = new Mock<IFormFile>();
            invalidFile.Setup(f => f.Length).Returns(1024);
            invalidFile.Setup(f => f.FileName).Returns("test.txt");

            var newClaim = new Claim { UserId = 1, Title = "Test", HoursWorked = 10, HourlyRate = 20 };

            // Act
            var result = await controller.SubmitClaim(newClaim, invalidFile.Object);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.False(viewResult.ViewData.ModelState.IsValid);
            Assert.True(viewResult.ViewData.ModelState.ContainsKey("SupportingDocument"));
            Assert.Equal("Invalid file type. Only .pdf, .docx, and .xlsx are allowed.", viewResult.ViewData.ModelState["SupportingDocument"]?.Errors[0].ErrorMessage);
        }

        [Fact]
        public async Task SubmitClaim_WithValidData_SavesToDatabase()
        {
            // Arrange
            await using var context = CreateContext();
            var controller = new ClaimsController(context, _mockWebHostEnvironment.Object);
            var validFile = new Mock<IFormFile>();
            validFile.Setup(f => f.Length).Returns(1024);
            validFile.Setup(f => f.FileName).Returns("test.pdf");
            validFile.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
                     .Returns(Task.CompletedTask);


            var newClaim = new Claim { UserId = 1, Title = "Valid Claim", HoursWorked = 15, HourlyRate = 25 };

            // Act
            var result = await controller.SubmitClaim(newClaim, validFile.Object);

            // Assert
            var redirectToActionResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Lecturer", redirectToActionResult.ActionName);

            var savedClaim = await context.Claims.FirstOrDefaultAsync(c => c.Title == "Valid Claim");
            Assert.NotNull(savedClaim);
            Assert.Equal("Pending Verification", savedClaim.Status);
        }

        [Fact]
        public async Task VerifyClaim_ChangesStatusTo_Verified()
        {
            // Arrange
            await using var context = CreateContext();
            var claim = new Claim { Id = 1, Status = "Pending Verification", UserId = 1 };
            context.Claims.Add(claim);
            await context.SaveChangesAsync();

            var controller = new ClaimsController(context, _mockWebHostEnvironment.Object);

            // Act
            await controller.VerifyClaim(1, 3);

            // Assert
            var updatedClaim = await context.Claims.FindAsync(1);
            Assert.Equal("Verified", updatedClaim?.Status);
        }

        [Fact]
        public async Task ApproveClaim_ChangesStatusTo_Approved()
        {
            // Arrange
            await using var context = CreateContext();
            var claim = new Claim { Id = 1, Status = "Verified", UserId = 1 };
            context.Claims.Add(claim);
            await context.SaveChangesAsync();

            var controller = new ClaimsController(context, _mockWebHostEnvironment.Object);

            // Act
            await controller.ApproveClaim(1, 4);

            // Assert
            var updatedClaim = await context.Claims.FindAsync(1);
            Assert.Equal("Approved", updatedClaim?.Status);
        }
    }
}

