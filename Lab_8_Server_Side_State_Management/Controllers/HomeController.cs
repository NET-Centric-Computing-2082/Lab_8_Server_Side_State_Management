using System.Diagnostics;
using Lab_8_Server_Side_State_Management.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab_8_Server_Side_State_Management.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            // Session: Track visit count
            int visitCount = HttpContext.Session.GetInt32("VisitCount") ?? 0;
            visitCount++;
            HttpContext.Session.SetInt32("VisitCount", visitCount);

            // TempData: Show welcome message only once
            if (visitCount == 1)
            {
                TempData["WelcomeMessage"] = "Welcome! This is your first visit.";
            }

            ViewBag.VisitCount = visitCount;
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
