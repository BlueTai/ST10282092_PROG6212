using System.ComponentModel.DataAnnotations;

namespace ST10282092_PROG6212_POE.Models
{
    public class User
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Surname { get; set; }
        
        [Required]
        public string? Email { get; set; } // Acts as Username
        
        [Required]
        public string? Password { get; set; } // Simple plain text for POE (Use hashing in real world)
        
        public string? Role { get; set; } // "HR", "Lecturer", "Programme Coordinator", "Academic Manager"
        
        // Specific for Lecturers (Managed by HR)
        public decimal HourlyRate { get; set; }
    }
}