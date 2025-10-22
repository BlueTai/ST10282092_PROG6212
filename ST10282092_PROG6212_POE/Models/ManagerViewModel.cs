﻿namespace ST10282092_PROG6212_POE.Models
{
    public class ManagerViewModel
    {
        public IEnumerable<Claim> PendingApprovalClaims { get; set; } = new List<Claim>();
        public User CurrentUser { get; set; } = null!;
    }
}


