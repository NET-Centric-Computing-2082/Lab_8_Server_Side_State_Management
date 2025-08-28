using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http; // for Session GetInt32/SetInt32

namespace StateManagementDemo.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Get current count (or 0), then increment and save back to Session
            int visitCount = HttpContext.Session.GetInt32("VisitCount") ?? 0;
            visitCount++;
            HttpContext.Session.SetInt32("VisitCount", visitCount);

            // One-time message with TempData (only on first visit)
            if (visitCount == 1)
            {
                TempData["WelcomeMessage"] = "Welcome! This is your first visit.";
            }

            ViewBag.VisitCount = visitCount;
            return View();
        }

        // (Optional) Reset endpoint to clear the session and demo again
        [HttpPost]
        public IActionResult Reset()
        {
            HttpContext.Session.Clear();
            TempData["WelcomeMessage"] = "Session reset! This will show once.";
            return RedirectToAction(nameof(Index));
        }
    }
}
