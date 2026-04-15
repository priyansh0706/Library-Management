using DotNET_IP.Data;
using DotNET_IP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DotNET_IP.Controllers
{
    public class BookController : Controller
    {
        private readonly AppDbContext _context;

        public BookController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Book
        public IActionResult Index(string? search, string? genre)
        {
            if (HttpContext.Session.GetString("UserEmail") == null)
                return RedirectToAction("Login", "Home");

            var books = _context.Books.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                books = books.Where(b =>
                    b.Title.Contains(search) ||
                    b.Author.Contains(search) ||
                    b.ISBN.Contains(search));
                ViewBag.Search = search;
            }

            if (!string.IsNullOrEmpty(genre) && genre != "All")
            {
                books = books.Where(b => b.Genre == genre);
                ViewBag.SelectedGenre = genre;
            }

            ViewBag.Genres = _context.Books.Select(b => b.Genre).Distinct().ToList();

            return View(books.OrderByDescending(b => b.AddedDate).ToList());
        }

        // GET: Book/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (HttpContext.Session.GetString("UserEmail") == null)
                return RedirectToAction("Login", "Home");

            if (id == null) return NotFound();

            var book = await _context.Books
                .Include(b => b.BookIssues!)
                    .ThenInclude(bi => bi.Member)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null) return NotFound();

            return View(book);
        }

        // GET: Book/Create
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("UserEmail") == null)
                return RedirectToAction("Login", "Home");

            return View();
        }

        // POST: Book/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            if (ModelState.IsValid)
            {
                book.AvailableCopies = book.TotalCopies;
                book.AddedDate = DateTime.Now;
                _context.Add(book);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Book added successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }

        // GET: Book/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (HttpContext.Session.GetString("UserEmail") == null)
                return RedirectToAction("Login", "Home");

            if (id == null) return NotFound();

            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            return View(book);
        }

        // POST: Book/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.Id) return NotFound();

            var existingBook = await _context.Books.FindAsync(id);
            if (existingBook == null) return NotFound();

            if (ModelState.IsValid)
            {
                // Calculate available copies change
                int copiesDiff = book.TotalCopies - existingBook.TotalCopies;
                existingBook.Title = book.Title;
                existingBook.Author = book.Author;
                existingBook.ISBN = book.ISBN;
                existingBook.Genre = book.Genre;
                existingBook.PublishedYear = book.PublishedYear;
                existingBook.TotalCopies = book.TotalCopies;
                existingBook.AvailableCopies = Math.Max(0, existingBook.AvailableCopies + copiesDiff);
                existingBook.Description = book.Description;
                existingBook.CoverImageUrl = book.CoverImageUrl;

                await _context.SaveChangesAsync();
                TempData["Success"] = "Book updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }

        // GET: Book/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (HttpContext.Session.GetString("UserEmail") == null)
                return RedirectToAction("Login", "Home");

            if (id == null) return NotFound();

            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
            if (book == null) return NotFound();

            return View(book);
        }

        // POST: Book/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                // Check if book has active issues
                var hasActiveIssues = await _context.BookIssues
                    .AnyAsync(bi => bi.BookId == id && bi.Status == "Issued");

                if (hasActiveIssues)
                {
                    TempData["Error"] = "Cannot delete book with active issues!";
                    return RedirectToAction(nameof(Index));
                }

                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Book deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
