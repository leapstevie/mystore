using Microsoft.Extensions.Options;
using MongoDB.Driver;
using PC_Store.Models;

namespace PC_Store.Data
{
    public class MongoDBService
    {
        private readonly IMongoCollection<ProductModel> _products;
        private readonly IMongoCollection<BrandModel> _brands;
        private readonly IMongoCollection<CategoriesModel> _categories;

        public MongoDBService(IOptions<MyStoreDatabaseSettings> storeDatabaseSettings)
        {
            var mongoClient = new MongoClient(storeDatabaseSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(storeDatabaseSettings.Value.Database);

            _products = mongoDatabase.GetCollection<ProductModel>(storeDatabaseSettings.Value.Products);
            _brands = mongoDatabase.GetCollection<BrandModel>(storeDatabaseSettings.Value.Brands);
            _categories = mongoDatabase.GetCollection<CategoriesModel>(storeDatabaseSettings.Value.Categories);
        }

        public IMongoCollection<ProductModel> Products => _products;
        public IMongoCollection<BrandModel> Brands => _brands;
        public IMongoCollection<CategoriesModel> Categories => _categories;

        // Product-related methods
        public async Task<List<ProductModel>> GetAllProductsAsync() =>
            await _products.Find(_ => true).ToListAsync();

        public async Task<ProductModel?> GetProductByIdAsync(string id) =>
            await _products.Find(p => p.Id == id).FirstOrDefaultAsync();

        // get products by category
        public async Task<List<ProductModel>> GetAccessoriesAsync() =>
            await _products.Find(p => p.Category == "Accessory").ToListAsync();

        public async Task CreateProductAsync(ProductModel product) =>   
            await _products.InsertOneAsync(product);

        public async Task UpdateProductAsync(string id, ProductModel updatedProduct) =>
            await _products.ReplaceOneAsync(p => p.Id == id, updatedProduct);

        public async Task DeleteProductAsync(string id) =>
            await _products.DeleteOneAsync(p => p.Id == id);


        // _brands-related methods
        public async Task<List<BrandModel>> GetAllBrandsAsync() =>
            await _brands.Find(_ => true).ToListAsync();

        public async Task<BrandModel?> GetBrandByIdAsync(string id) =>
            await _brands.Find(b => b.Id == id).FirstOrDefaultAsync();

        // Get distinct brands and categories
        public async Task<List<string>> GetDetailBrandsAsync()
        {
            return await _products.Distinct<string>("brand", FilterDefinition<ProductModel>.Empty).ToListAsync();
        }

        public async Task<List<string>> GetDetailCategoriesAsync()
        {
            return await _products.Distinct<string>("category", FilterDefinition<ProductModel>.Empty).ToListAsync();
        }

        // _categories-related methods
        public async Task<List<CategoriesModel>> GetAllCategoriesAsync() =>
            await _categories.Find(_ => true).ToListAsync();

        public async Task<CategoriesModel?> GetCategoryByIdAsync(string id) =>
            await _categories.Find(c => c.Id == id).FirstOrDefaultAsync();

    }
}
