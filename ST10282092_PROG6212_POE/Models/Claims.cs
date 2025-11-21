﻿﻿namespace ST10282092_PROG6212_POE.Models
{
    public sealed class Claim
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int HoursWorked { get; set; }
        public decimal HourlyRate { get; set; }
        public string? Notes { get; set; } = string.Empty;
        public string? SupportingDocumentPath { get; set; }
        public DateTime DateSubmitted { get; set; }
        public string Status { get; set; } = string.Empty;  // e.g., "Pending Verification", "Verified", "Approved", "Rejected"

        // Foreign Key for User
        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
