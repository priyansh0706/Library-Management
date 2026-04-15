using DotNET_IP.Data;
using DotNET_IP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DotNET_IP.Controllers
{
    public class BookIssueController : Controller
    {
        private readonly AppDbContext _context;

        public BookIssueController(AppDbContext context)
        {
            _context = context;
        }

        // GET: BookIssue
        public IActionResult Index(string? status)
        {
            if (HttpContext.Session.GetString("UserEmail") == null)
                return RedirectToAction("Login", "Home");

            // Auto-update overdue status
            var overdueIssues = _context.BookIssues
                .Where(bi => bi.Status == "Issued" && bi.DueDate < DateTime.Now)
                .ToList();

            foreach (var issue in overdueIssues)
            {
                issue.Status = "Overdue";
                // Calculate fine: Rs 5 per day overdue
                var daysOverdue = (DateTime.Now - issue.DueDate).Days;
                issue.Fine = daysOverdue * 5m;
            }
            if (overdueIssues.Any())
                _context.SaveChanges();

            var bookIssues = _context.BookIssues
                .Include(bi => bi.Book)
                .Include(bi => bi.Member)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status) && status != "All")
            {
                bookIssues = bookIssues.Where(bi => bi.Status == status);
                ViewBag.SelectedStatus = status;
            }

            return View(bookIssues.OrderByDescending(bi => bi.IssueDate).ToList());
        }

        // GET: BookIssue/Issue
        public IActionResult Issue()
        {
            if (HttpContext.Session.GetString("UserEmail") == null)
                return RedirectToAction("Login", "Home");

            ViewBag.Books = new SelectList(
                _context.Books.Where(b => b.AvailableCopies > 0).ToList(),
                "Id", "Title");
            ViewBag.Members = new SelectList(
                _context.Members.Where(m => m.IsActive).ToList(),
                "Id", "Name");

            return View(new BookIssue());
        }

        // POST: BookIssue/Issue
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Issue(BookIssue bookIssue)
        {
            // Remove navigation property validations
            ModelState.Remove("Book");
            ModelState.Remove("Member");

            if (ModelState.IsValid)
            {
                var book = await _context.Books.FindAsync(bookIssue.BookId);
                if (book == null || book.AvailableCopies <= 0)
                {
                    TempData["Error"] = "Book is not available for issue!";
                    return RedirectToAction(nameof(Index));
                }

                // Check if member already has this book
                var existingIssue = await _context.BookIssues
                    .AnyAsync(bi => bi.BookId == bookIssue.BookId
                                 && bi.MemberId == bookIssue.MemberId
                                 && bi.Status == "Issued");

                if (existingIssue)
                {
                    TempData["Error"] = "This member already has this book issued!";
                    ViewBag.Books = new SelectList(_context.Books.Where(b => b.AvailableCopies > 0).ToList(), "Id", "Title");
                    ViewBag.Members = new SelectList(_context.Members.Where(m => m.IsActive).ToList(), "Id", "Name");
                    return View(bookIssue);
                }

                bookIssue.IssueDate = DateTime.Now;
                bookIssue.Status = "Issued";
                bookIssue.Fine = 0;

                book.AvailableCopies--;

                _context.Add(bookIssue);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Book issued successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Books = new SelectList(_context.Books.Where(b => b.AvailableCopies > 0).ToList(), "Id", "Title");
            ViewBag.Members = new SelectList(_context.Members.Where(m => m.IsActive).ToList(), "Id", "Name");
            return View(bookIssue);
        }

        // GET: BookIssue/Return/5
        public async Task<IActionResult> Return(int? id)
        {
            if (HttpContext.Session.GetString("UserEmail") == null)
                return RedirectToAction("Login", "Home");

            if (id == null) return NotFound();

            var bookIssue = await _context.BookIssues
                .Include(bi => bi.Book)
                .Include(bi => bi.Member)
                .FirstOrDefaultAsync(bi => bi.Id == id);

            if (bookIssue == null) return NotFound();

            if (bookIssue.Status == "Returned")
            {
                TempData["Error"] = "This book has already been returned!";
                return RedirectToAction(nameof(Index));
            }

            // Calculate fine if overdue
            if (bookIssue.DueDate < DateTime.Now)
            {
                var daysOverdue = (DateTime.Now - bookIssue.DueDate).Days;
                bookIssue.Fine = daysOverdue * 5m;
            }

            return View(bookIssue);
        }

        // POST: BookIssue/Return/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReturnConfirmed(int id)
        {
            var bookIssue = await _context.BookIssues
                .Include(bi => bi.Book)
                .FirstOrDefaultAsync(bi => bi.Id == id);

            if (bookIssue == null) return NotFound();

            bookIssue.ReturnDate = DateTime.Now;
            bookIssue.Status = "Returned";

            // Calculate final fine
            if (bookIssue.DueDate < DateTime.Now)
            {
                var daysOverdue = (DateTime.Now - bookIssue.DueDate).Days;
                bookIssue.Fine = daysOverdue * 5m;
            }
            else
            {
                bookIssue.Fine = 0;
            }

            // Restore book copy
            if (bookIssue.Book != null)
            {
                bookIssue.Book.AvailableCopies++;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Book returned successfully!" +
                (bookIssue.Fine > 0 ? $" Fine: ₹{bookIssue.Fine}" : "");
            return RedirectToAction(nameof(Index));
        }

        // GET: BookIssue/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (HttpContext.Session.GetString("UserEmail") == null)
                return RedirectToAction("Login", "Home");

            if (id == null) return NotFound();

            var bookIssue = await _context.BookIssues
                .Include(bi => bi.Book)
                .Include(bi => bi.Member)
                .FirstOrDefaultAsync(bi => bi.Id == id);

            if (bookIssue == null) return NotFound();

            return View(bookIssue);
        }
    }
}
