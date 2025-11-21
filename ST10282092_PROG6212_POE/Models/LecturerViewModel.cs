﻿namespace ST10282092_PROG6212_POE.Models
{
    public class LecturerViewModel
    {
        public Claim NewClaim { get; set; } = new();
        public IEnumerable<Claim> ClaimHistory { get; set; } = new List<Claim>();
        public User? CurrentUser { get; set; } = null!;
    }
}

