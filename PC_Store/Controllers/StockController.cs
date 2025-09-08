using Microsoft.AspNetCore.Mvc;
using PC_Store.Data;
using PC_Store.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PC_Store.Controllers
{
    public class StockController : Controller
    {
        private readonly MongoDBService _mongoDBService;

        public StockController(MongoDBService mongoDBService)
        {
            _mongoDBService = mongoDBService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _mongoDBService.GetAllProductsAsync();
            return View(products);
        }
    }
}