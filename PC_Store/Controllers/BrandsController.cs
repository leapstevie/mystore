using Microsoft.AspNetCore.Mvc;
using PC_Store.Data;
using PC_Store.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PC_Store.Controllers
{
    public class BrandsController : Controller
    {
        private readonly MongoDBService _mongoDBService;

        public BrandsController(MongoDBService mongoDBService)
        {
            _mongoDBService = mongoDBService;
        }

        public async Task<IActionResult> Index()
        {
            var brands = await _mongoDBService.GetAllBrandsAsync();
            return View(brands);
        }

    }
}