using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PC_Store.Data;
using PC_Store.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace PC_Store.Controllers
{
    public class ProductsController : Controller
    {
        private readonly MongoDBService _mongoDBService;

        public ProductsController(MongoDBService mongoDBService)
        {
            _mongoDBService = mongoDBService;
        }

        // GET: Products
        public async Task<IActionResult> Index()
        {
            List<ProductModel> products = await _mongoDBService.GetAllProductsAsync();
            return View(products);
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var product = await _mongoDBService.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Products/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // Get unique brands and categories for dropdowns
            var brands = await _mongoDBService.GetDetailBrandsAsync();
            var categories = await _mongoDBService.GetDetailCategoriesAsync();

            ViewBag.Brands = new SelectList(brands);
            ViewBag.Categories = new SelectList(categories);

            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductModel product)
        {
            ModelState.Remove("ImageUrl");

            if (ModelState.IsValid)
            {
                // Handle image upload (same as before)
                if (product.ImageFile != null && product.ImageFile.Length > 0)
                {
                    string fileName = Guid.NewGuid() + Path.GetExtension(product.ImageFile.FileName);
                    string uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products");

                    if (!Directory.Exists(uploadDir))
                        Directory.CreateDirectory(uploadDir);

                    string filePath = Path.Combine(uploadDir, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await product.ImageFile.CopyToAsync(stream);
                    }

                    product.ImageUrl = "/images/products/" + fileName;
                }

                // Handle gallery images (same as before)
                product.ImageDetails = new List<string>();
                if (product.ImageDetailFiles != null && product.ImageDetailFiles.Count > 0)
                {
                    foreach (var file in product.ImageDetailFiles)
                    {
                        if (file.Length > 0)
                        {
                            string detailName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                            string uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products");

                            string detailPath = Path.Combine(uploadDir, detailName);
                            using (var stream = new FileStream(detailPath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            product.ImageDetails.Add("/images/products/" + detailName);
                        }
                    }
                }

                product.CreatedAt = DateTime.UtcNow;
                await _mongoDBService.CreateProductAsync(product);
                return RedirectToAction("Index");
            }

            // Reload dropdowns if validation fails
            var brands = await _mongoDBService.GetDetailBrandsAsync();
            var categories = await _mongoDBService.GetDetailCategoriesAsync();

            ViewBag.Brands = new SelectList(brands);
            ViewBag.Categories = new SelectList(categories);

            return View(product);
        }

        // GET: Products/Edit
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var product = await _mongoDBService.GetProductByIdAsync(id);
            if (product == null)
                return NotFound();

            return View(product);///
        }

        // POST: Products/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, ProductModel product)
        {
            if (id != product.Id)
                return NotFound();

            var existingProduct = await _mongoDBService.GetProductByIdAsync(id);

            // Handle image updates
            if (product.ImageFile != null && product.ImageFile.Length > 0)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(product.ImageFile.FileName);
                string uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products");

                if (!Directory.Exists(uploadDir))
                    Directory.CreateDirectory(uploadDir);

                string filePath = Path.Combine(uploadDir, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await product.ImageFile.CopyToAsync(stream);
                }

                // Delete old main image
                if (!string.IsNullOrEmpty(existingProduct.ImageUrl))
                {
                    string oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", existingProduct.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                product.ImageUrl = "/images/products/" + fileName;
            }
            else
            {
                product.ImageUrl = existingProduct.ImageUrl;
            }

            // Handle gallery images
            product.ImageDetails = existingProduct.ImageDetails ?? new List<string>();
            if (product.ImageDetailFiles != null && product.ImageDetailFiles.Count > 0)
            {
                foreach (var file in product.ImageDetailFiles)
                {
                    if (file.Length > 0)
                    {
                        string detailName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                        string uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products");

                        string detailPath = Path.Combine(uploadDir, detailName);
                        using (var stream = new FileStream(detailPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        product.ImageDetails.Add("/images/products/" + detailName);
                    }
                }
            }

            await _mongoDBService.UpdateProductAsync(id, product);
            return RedirectToAction(nameof(Index));
        }

        // POST: Products/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var product = await _mongoDBService.GetProductByIdAsync(id);

            // Delete main image
            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", product.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            // Delete gallery images
            if (product.ImageDetails != null && product.ImageDetails.Count > 0)
            {
                foreach (var img in product.ImageDetails)
                {
                    string imgPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", img.TrimStart('/'));
                    if (System.IO.File.Exists(imgPath))
                    {
                        System.IO.File.Delete(imgPath);
                    }
                }
            }

            await _mongoDBService.DeleteProductAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
