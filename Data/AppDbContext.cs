using DotNET_IP.Models;
using Microsoft.EntityFrameworkCore;

namespace DotNET_IP.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<BookIssue> BookIssues { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed admin user
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                Name = "Admin",
                Email = "admin@library.com",
                Password = "admin123",
                Role = "Admin"
            });

            // Seed sample books
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", ISBN = "978-0743273565", Genre = "Fiction", PublishedYear = 1925, TotalCopies = 5, AvailableCopies = 5, Description = "A story of the mysteriously wealthy Jay Gatsby and his love for Daisy Buchanan.", AddedDate = new DateTime(2026, 1, 1) },
                new Book { Id = 2, Title = "To Kill a Mockingbird", Author = "Harper Lee", ISBN = "978-0061120084", Genre = "Fiction", PublishedYear = 1960, TotalCopies = 3, AvailableCopies = 3, Description = "The unforgettable novel of a childhood in a sleepy Southern town.", AddedDate = new DateTime(2026, 1, 1) },
                new Book { Id = 3, Title = "1984", Author = "George Orwell", ISBN = "978-0451524935", Genre = "Dystopian", PublishedYear = 1949, TotalCopies = 4, AvailableCopies = 4, Description = "A dystopian social science fiction novel and cautionary tale about the dangers of totalitarianism.", AddedDate = new DateTime(2026, 1, 1) },
                new Book { Id = 4, Title = "Clean Code", Author = "Robert C. Martin", ISBN = "978-0132350884", Genre = "Technology", PublishedYear = 2008, TotalCopies = 2, AvailableCopies = 2, Description = "A handbook of agile software craftsmanship.", AddedDate = new DateTime(2026, 1, 1) },
                new Book { Id = 5, Title = "The Pragmatic Programmer", Author = "David Thomas & Andrew Hunt", ISBN = "978-0135957059", Genre = "Technology", PublishedYear = 2019, TotalCopies = 3, AvailableCopies = 3, Description = "Your journey to mastery in software development.", AddedDate = new DateTime(2026, 1, 1) }
            );

            // Seed sample members
            modelBuilder.Entity<Member>().HasData(
                new Member { Id = 1, Name = "Rahul Sharma", Email = "rahul@email.com", Phone = "9876543210", Address = "123 Main St, Mumbai", MembershipDate = new DateTime(2026, 1, 15), MembershipType = "Premium", IsActive = true },
                new Member { Id = 2, Name = "Priya Patel", Email = "priya@email.com", Phone = "9876543211", Address = "456 Oak Ave, Delhi", MembershipDate = new DateTime(2026, 2, 1), MembershipType = "Student", IsActive = true },
                new Member { Id = 3, Name = "Amit Kumar", Email = "amit@email.com", Phone = "9876543212", Address = "789 Pine Rd, Bangalore", MembershipDate = new DateTime(2026, 2, 20), MembershipType = "Standard", IsActive = true }
            );

            // Configure relationships
            modelBuilder.Entity<BookIssue>()
                .HasOne(bi => bi.Book)
                .WithMany(b => b.BookIssues)
                .HasForeignKey(bi => bi.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BookIssue>()
                .HasOne(bi => bi.Member)
                .WithMany(m => m.BookIssues)
                .HasForeignKey(bi => bi.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
