using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace PC_Store.Models.Api
{
    public class CreateProductRequest
    {
        [Required]
        [StringLength(50)]
        public string ModelNumber { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string Brand { get; set; }

        [Required]
        [StringLength(50)]
        public string Category { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        public IFormFile ImageFile { get; set; }
        public List<IFormFile> ImageDetailFiles { get; set; }

        public string Specifications { get; set; }

        [Range(0, int.MaxValue)]
        public int CurrentStock { get; set; }

        [Range(0, int.MaxValue)]
        public int StockLimit { get; set; }
    }

    public class ProductResponse
    {
        public string Id { get; set; }
        public string ModelNumber { get; set; }
        public string Name { get; set; }
        public string Brand { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public List<string> ImageDetails { get; set; }
        public string Specifications { get; set; }
        public int CurrentStock { get; set; }
        public int StockLimit { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class UpdateProductRequest
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string Brand { get; set; }

        [Required]
        [StringLength(50)]
        public string Category { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        public string Specifications { get; set; }

        [Range(0, int.MaxValue)]
        public int CurrentStock { get; set; }

        [Range(0, int.MaxValue)]
        public int StockLimit { get; set; }
    }

    //public class UpdateProductImagesRequest
    //{
    //    public IFormFile ImageFile { get; set; }
    //    public List<IFormFile> ImageDetailFiles { get; set; }
    //}
}