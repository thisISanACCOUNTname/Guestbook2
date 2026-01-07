using Microsoft.AspNetCore.Mvc;

namespace Guestbook.Controllers
{
    public class AdminAccessController : Controller
    {
        // POST: /AdminAccess/Enter
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enter(string password, string returnUrl = "/")
        {
            // Example password; change or move to config for real projects
            const string AdminPassword = "password123";

            if (!string.IsNullOrEmpty(password) && password == AdminPassword)
            {
                return RedirectToAction("Index", "Comments", new { area = "Admin" });
            }

            TempData["AdminError"] = "Invalid admin password.";
            // Redirect back to the page the user came from
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }
    }
}
