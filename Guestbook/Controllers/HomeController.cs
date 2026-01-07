using System.Diagnostics;
using Guestbook.Data;
using Guestbook.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Guestbook.Controllers
{
    public class HomeController : Controller
    {
        private readonly GuestbookContext _db;

        public HomeController(GuestbookContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var comments = await _db.Comments.OrderByDescending(c => c.CreatedAt).ToListAsync();
            return View(comments);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Message")] Comment comment)
        {
            if (ModelState.IsValid)
            {
                comment.CreatedAt = DateTime.UtcNow;
                _db.Comments.Add(comment);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            // If invalid, re-fetch and return view
            var comments = await _db.Comments.OrderByDescending(c => c.CreatedAt).ToListAsync();
            return View("Index", comments);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
