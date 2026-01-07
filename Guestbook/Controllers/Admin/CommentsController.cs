using Guestbook.Data;
using Guestbook.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Guestbook.Controllers.Admin
{
    [Area("Admin")]
    public class CommentsController : Controller
    {
        private readonly GuestbookContext _db;

        public CommentsController(GuestbookContext db)
        {
            _db = db;
        }

        // GET: Admin/Comments
        public async Task<IActionResult> Index()
        {
            return View(await _db.Comments.OrderByDescending(c => c.CreatedAt).ToListAsync());
        }

        // GET: Admin/Comments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var comment = await _db.Comments.FirstOrDefaultAsync(c => c.Id == id);
            if (comment == null) return NotFound();
            return View(comment);
        }

        // GET: Admin/Comments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var comment = await _db.Comments.FindAsync(id);
            if (comment == null) return NotFound();
            return View(comment);
        }

        // POST: Admin/Comments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Message,CreatedAt")] Comment comment)
        {
            if (id != comment.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _db.Update(comment);
                    await _db.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CommentExists(comment.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(comment);
        }

        // GET: Admin/Comments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var comment = await _db.Comments.FirstOrDefaultAsync(c => c.Id == id);
            if (comment == null) return NotFound();
            return View(comment);
        }

        // POST: Admin/Comments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var comment = await _db.Comments.FindAsync(id);
            if (comment != null)
            {
                _db.Comments.Remove(comment);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool CommentExists(int id) => _db.Comments.Any(e => e.Id == id);
    }
}
