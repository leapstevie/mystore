using Microsoft.AspNetCore.Mvc;
using PC_Store.Data;
using PC_Store.Models;
using PC_Store.Models.Api;

[ApiController]
[Route("api/products")]
[Produces("application/json")]
public class ProductsApiController : ControllerBase
{
    private readonly MongoDBService _mongoDBService;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<ProductsApiController> _logger;

    public ProductsApiController(
        MongoDBService mongoDBService,
        IWebHostEnvironment env,
        ILogger<ProductsApiController> logger)
    {
        _mongoDBService = mongoDBService;
        _env = env;
        _logger = logger;
    }

    [HttpGet]
    public async Task<List<ProductResponse>> GetAllProducts()
    {
        var products = await _mongoDBService.GetAllProductsAsync();
        return products.Select(MapToResponse).ToList();
    }

    [HttpGet("{id}")]
    public async Task<ProductResponse?> GetProduct(string id)
    {
        var product = await _mongoDBService.GetProductByIdAsync(id);
        return product == null ? null : MapToResponse(product);
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<ProductResponse?> CreateProduct(CreateProductRequest request)
    {
        var product = new ProductModel
        {
            ModelNumber = request.ModelNumber,
            Name = request.Name,
            Brand = request.Brand,
            Category = request.Category,
            Price = (double)request.Price,
            Specifications = request.Specifications,
            CurrentStock = request.CurrentStock,
            StockLimit = request.StockLimit,
            CreatedAt = DateTime.UtcNow
        };

        if (request.ImageFile != null)
        {
            product.ImageUrl = await SaveImage(request.ImageFile, "products");
        }

        if (request.ImageDetailFiles?.Count > 0)
        {
            product.ImageDetails = new List<string>();
            foreach (var file in request.ImageDetailFiles)
            {
                if (file.Length > 0)
                {
                    product.ImageDetails.Add(await SaveImage(file, "products/details"));
                }
            }
        }

        await _mongoDBService.CreateProductAsync(product);
        return MapToResponse(product);
    }



    [HttpDelete("{id}")]
    public async Task DeleteProduct(string id)
    {
        var product = await _mongoDBService.GetProductByIdAsync(id);
        if (product == null) return;

        if (!string.IsNullOrEmpty(product.ImageUrl))
        {
            DeleteImage(product.ImageUrl);
        }

        if (product.ImageDetails?.Count > 0)
        {
            foreach (var imageUrl in product.ImageDetails)
            {
                DeleteImage(imageUrl);
            }
        }

        await _mongoDBService.DeleteProductAsync(id);
    }

    private async Task<string> SaveImage(IFormFile imageFile, string subfolder)
    {
        var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", subfolder);
        Directory.CreateDirectory(uploadsDir);

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
        var filePath = Path.Combine(uploadsDir, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await imageFile.CopyToAsync(stream);
        }

        return $"/images/{fileName}";
    }

    private void DeleteImage(string imageUrl)
    {
        var imagePath = Path.Combine(_env.WebRootPath, imageUrl.TrimStart('/'));
        if (System.IO.File.Exists(imagePath))
        {
            System.IO.File.Delete(imagePath);
        }
    }

    private ProductResponse MapToResponse(ProductModel product)
    {
        return new ProductResponse
        {
            Id = product.Id,
            ModelNumber = product.ModelNumber,
            Name = product.Name,
            Brand = product.Brand,
            Category = product.Category,
            Price = (decimal)product.Price,
            ImageUrl = product.ImageUrl,
            ImageDetails = product.ImageDetails,
            Specifications = product.Specifications,
            CurrentStock = product.CurrentStock,
            StockLimit = product.StockLimit,
            CreatedAt = product.CreatedAt
        };
    }
}
