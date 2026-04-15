using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DotNET_IP.Models
{
    public class BookIssue
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Book")]
        public int BookId { get; set; }

        [Required]
        [Display(Name = "Member")]
        public int MemberId { get; set; }

        [Display(Name = "Issue Date")]
        public DateTime IssueDate { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Due Date")]
        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(14);

        [Display(Name = "Return Date")]
        public DateTime? ReturnDate { get; set; }

        [Required]
        public string Status { get; set; } = "Issued"; // Issued, Returned, Overdue

        [Column(TypeName = "decimal(10,2)")]
        public decimal Fine { get; set; } = 0;

        // Navigation properties
        [ForeignKey("BookId")]
        public Book? Book { get; set; }

        [ForeignKey("MemberId")]
        public Member? Member { get; set; }
    }
}
