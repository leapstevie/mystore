using Microsoft.AspNetCore.Mvc;
using PC_Store.Data;
using PC_Store.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PC_Store.Controllers
{
    public class AccessoriesController : Controller
    {
        private readonly MongoDBService _mongoDBService;

        public AccessoriesController(MongoDBService mongoDBService)
        {
            _mongoDBService = mongoDBService;
        }

        public async Task<IActionResult> Index()
        {
            var Accessory = await _mongoDBService.GetAccessoriesAsync();
            return View(Accessory);
        }
    }
}