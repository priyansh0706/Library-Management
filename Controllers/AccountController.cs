using Microsoft.AspNetCore.Mvc;
using DotNET_IP.Models;
using DotNET_IP.Data;

namespace DotNET_IP.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            var user = _context.Users
                .FirstOrDefault(e => e.Email == email && e.Password == password);

            if (user != null)
            {
                HttpContext.Session.SetString("UserId", user.Id.ToString());
                HttpContext.Session.SetString("UserEmail", user.Email);
                HttpContext.Session.SetString("UserName", user.Name);
                HttpContext.Session.SetString("Role", user.Role);

                return RedirectToAction("Dashboard", "Home");
            }

            ViewBag.Error = "Invalid credentials!";
            return View();
        }

        public ActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}