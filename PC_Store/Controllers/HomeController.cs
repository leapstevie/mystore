using System.Diagnostics;
using Admin_Pcstore;
using Microsoft.AspNetCore.Mvc;
using PC_Store.Models;

namespace Admin_Pcstore.Controllers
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
            var viewPath = Path.Combine("Views", "Home", "Index.cshtml");
            if (!System.IO.File.Exists(Path.Combine(Directory.GetCurrentDirectory(), viewPath)))
            {
                throw new FileNotFoundException($"View not found at: {viewPath}");
            }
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
