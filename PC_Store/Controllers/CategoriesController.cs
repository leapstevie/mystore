using Microsoft.AspNetCore.Mvc;
using PC_Store.Models;
using PC_Store.Data;
using System.Threading.Tasks;

namespace PC_Store.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly MongoDBService _mongoDBService;

        public CategoriesController(MongoDBService mongoDBService)
        {
            _mongoDBService = mongoDBService;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _mongoDBService.GetAllCategoriesAsync();
            return View(categories);
        }

        public IActionResult Create()
        {
            return View();
        }
    }
}