using DotNET_IP.Data;
using DotNET_IP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace DotNET_IP.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // If logged in, redirect to dashboard
            if (HttpContext.Session.GetString("UserEmail") != null)
            {
                return RedirectToAction("Dashboard");
            }
            return View();
        }

        public ActionResult Login()
        {
            // If already logged in, go to dashboard
            if (HttpContext.Session.GetString("UserEmail") != null)
            {
                return RedirectToAction("Dashboard");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _context.Users
                .FirstOrDefault(e => e.Email == email && e.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Invalid email or password";
                return View();
            }

            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("Role", user.Role);

            return RedirectToAction("Dashboard");
        }

        public IActionResult Dashboard()
        {
            if (HttpContext.Session.GetString("UserEmail") == null)
            {
                return RedirectToAction("Login");
            }

            var model = new DashboardViewModel
            {
                TotalBooks = _context.Books.Count(),
                TotalMembers = _context.Members.Count(),
                ActiveIssues = _context.BookIssues.Count(bi => bi.Status == "Issued"),
                OverdueBooks = _context.BookIssues.Count(bi => bi.Status == "Issued" && bi.DueDate < DateTime.Now),
                TotalAvailableCopies = _context.Books.Sum(b => b.AvailableCopies),
                ActiveMembers = _context.Members.Count(m => m.IsActive),
                RecentIssues = _context.BookIssues
                    .Include(bi => bi.Book)
                    .Include(bi => bi.Member)
                    .OrderByDescending(bi => bi.IssueDate)
                    .Take(5)
                    .ToList(),
                RecentBooks = _context.Books
                    .OrderByDescending(b => b.AddedDate)
                    .Take(5)
                    .ToList(),
                RecentMembers = _context.Members
                    .OrderByDescending(m => m.MembershipDate)
                    .Take(5)
                    .ToList()
            };

            return View(model);
        }

        public ActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
