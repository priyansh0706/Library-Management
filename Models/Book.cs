using System.ComponentModel.DataAnnotations;

namespace DotNET_IP.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200)]
        public required string Title { get; set; }

        [Required(ErrorMessage = "Author is required")]
        [StringLength(150)]
        public required string Author { get; set; }

        [Required(ErrorMessage = "ISBN is required")]
        [StringLength(20)]
        public required string ISBN { get; set; }

        [Required(ErrorMessage = "Genre is required")]
        [StringLength(50)]
        public required string Genre { get; set; }

        [Display(Name = "Published Year")]
        [Range(1000, 2100)]
        public int PublishedYear { get; set; }

        [Required]
        [Display(Name = "Total Copies")]
        [Range(1, 10000)]
        public int TotalCopies { get; set; }

        [Display(Name = "Available Copies")]
        public int AvailableCopies { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [Display(Name = "Cover Image URL")]
        [StringLength(500)]
        public string? CoverImageUrl { get; set; }

        [Display(Name = "Date Added")]
        public DateTime AddedDate { get; set; } = DateTime.Now;

        // Navigation
        public ICollection<BookIssue>? BookIssues { get; set; }
    }
}
