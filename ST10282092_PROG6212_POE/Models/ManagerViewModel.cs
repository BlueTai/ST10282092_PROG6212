namespace ST10282092_PROG6212_POE.Models
{
    public class ManagerViewModel
    {
        public User CurrentUser { get; set; } = null!;
        public IEnumerable<Claim> VerifiedClaims { get; set; } = new List<Claim>();
    }
}

