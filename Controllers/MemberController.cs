using DotNET_IP.Data;
using DotNET_IP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DotNET_IP.Controllers
{
    public class MemberController : Controller
    {
        private readonly AppDbContext _context;

        public MemberController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Member
        public IActionResult Index(string? search)
        {
            if (HttpContext.Session.GetString("UserEmail") == null)
                return RedirectToAction("Login", "Home");

            var members = _context.Members.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                members = members.Where(m =>
                    m.Name.Contains(search) ||
                    m.Email.Contains(search) ||
                    m.Phone.Contains(search));
                ViewBag.Search = search;
            }

            return View(members.OrderByDescending(m => m.MembershipDate).ToList());
        }

        // GET: Member/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (HttpContext.Session.GetString("UserEmail") == null)
                return RedirectToAction("Login", "Home");

            if (id == null) return NotFound();

            var member = await _context.Members
                .Include(m => m.BookIssues!)
                    .ThenInclude(bi => bi.Book)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (member == null) return NotFound();

            return View(member);
        }

        // GET: Member/Create
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("UserEmail") == null)
                return RedirectToAction("Login", "Home");

            return View();
        }

        // POST: Member/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Member member)
        {
            if (ModelState.IsValid)
            {
                member.MembershipDate = DateTime.Now;
                member.IsActive = true;
                _context.Add(member);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Member added successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        // GET: Member/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (HttpContext.Session.GetString("UserEmail") == null)
                return RedirectToAction("Login", "Home");

            if (id == null) return NotFound();

            var member = await _context.Members.FindAsync(id);
            if (member == null) return NotFound();

            return View(member);
        }

        // POST: Member/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Member member)
        {
            if (id != member.Id) return NotFound();

            var existingMember = await _context.Members.FindAsync(id);
            if (existingMember == null) return NotFound();

            if (ModelState.IsValid)
            {
                existingMember.Name = member.Name;
                existingMember.Email = member.Email;
                existingMember.Phone = member.Phone;
                existingMember.Address = member.Address;
                existingMember.MembershipType = member.MembershipType;
                existingMember.IsActive = member.IsActive;

                await _context.SaveChangesAsync();
                TempData["Success"] = "Member updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        // GET: Member/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (HttpContext.Session.GetString("UserEmail") == null)
                return RedirectToAction("Login", "Home");

            if (id == null) return NotFound();

            var member = await _context.Members.FirstOrDefaultAsync(m => m.Id == id);
            if (member == null) return NotFound();

            return View(member);
        }

        // POST: Member/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member != null)
            {
                var hasActiveIssues = await _context.BookIssues
                    .AnyAsync(bi => bi.MemberId == id && bi.Status == "Issued");

                if (hasActiveIssues)
                {
                    TempData["Error"] = "Cannot delete member with active book issues!";
                    return RedirectToAction(nameof(Index));
                }

                _context.Members.Remove(member);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Member deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
