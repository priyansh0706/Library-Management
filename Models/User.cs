using System.ComponentModel.DataAnnotations;

namespace DotNET_IP.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 4)]
        public required string Password { get; set; }

        [Required]
        public string Role { get; set; } = "Librarian"; // "Admin" or "Librarian"
    }
}
