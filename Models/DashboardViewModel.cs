namespace DotNET_IP.Models
{
    public class DashboardViewModel
    {
        public int TotalBooks { get; set; }
        public int TotalMembers { get; set; }
        public int ActiveIssues { get; set; }
        public int OverdueBooks { get; set; }
        public int TotalAvailableCopies { get; set; }
        public int ActiveMembers { get; set; }

        public List<BookIssue> RecentIssues { get; set; } = new();
        public List<Book> RecentBooks { get; set; } = new();
        public List<Member> RecentMembers { get; set; } = new();
    }
}
