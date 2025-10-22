﻿namespace ST10282092_PROG6212_POE.Models
{
    public class CoordinatorViewModel
    {
        public IEnumerable<Claim> PendingVerificationClaims { get; set; } = new List<Claim>();
        public User CurrentUser { get; set; } = null!;
    }
}

