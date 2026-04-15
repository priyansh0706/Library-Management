using System.ComponentModel.DataAnnotations;

namespace DotNET_IP.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Phone is required")]
        [Phone]
        [StringLength(15)]
        public required string Phone { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }

        [Display(Name = "Membership Date")]
        public DateTime MembershipDate { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Membership Type")]
        public string MembershipType { get; set; } = "Standard"; // Standard, Premium, Student

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        // Navigation
        public ICollection<BookIssue>? BookIssues { get; set; }
    }
}
