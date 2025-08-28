using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SummernoteDemo.Models;

namespace SummernoteDemo.Controllers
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
            return View();
        }
        public IActionResult Editor()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Editor(string content)
        {
            ViewBag.HtmlContent = content;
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
