using System.Diagnostics;
using Hangfire;
using HangFireTesting.Models;
using Microsoft.AspNetCore.Mvc;

namespace HangFireTesting.Controllers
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
            BackgroundJob.Enqueue(() => Console.WriteLine("Immediate Job Triggered!"));

            // Delayed job (runs after 2 minutes)
            BackgroundJob.Schedule(() => Console.WriteLine("Delayed Job Executed!"), TimeSpan.FromMinutes(2));
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
