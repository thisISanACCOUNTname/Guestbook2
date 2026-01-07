using Guestbook.Data;
using Guestbook.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Guestbook.Controllers
{
    public class CommentsController : Controller
    {
        private readonly GuestbookContext _db;

        public CommentsController(GuestbookContext db)
        {
            _db = db;
        }

        // GET: /Comments/Public
        public async Task<IActionResult> Public()
        {
            var comments = await _db.Comments
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
            return View(comments);
        }

        // POST: /Comments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Message")] Comment comment)
        {
            if (ModelState.IsValid)
            {
                comment.CreatedAt = DateTime.UtcNow;
                _db.Comments.Add(comment);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Public));
            }

            var comments = await _db.Comments.OrderByDescending(c => c.CreatedAt).ToListAsync();
            return View("Public", comments);
        }

        // POST: /Comments/Like/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Like(int id, string? returnUrl)
        {
            var comment = await _db.Comments.FindAsync(id);
            if (comment != null)
            {
                comment.Likes++;
                await _db.SaveChangesAsync();
            }
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction(nameof(Public));
        }

        // POST: /Comments/Dislike/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Dislike(int id, string? returnUrl)
        {
            var comment = await _db.Comments.FindAsync(id);
            if (comment != null)
            {
                comment.Dislikes++;
                await _db.SaveChangesAsync();
            }
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction(nameof(Public));
        }
    }
}
