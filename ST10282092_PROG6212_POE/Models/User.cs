﻿namespace ST10282092_PROG6212_POE.Models
{
    public sealed class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // "Lecturer", "Programme Coordinator", "Academic Manager"

        public ICollection<Claim> Claims { get; set; } = new List<Claim>();
    }
}

