using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace PC_Store.Models
{
    public class ProductModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("modelNumber")]
        public string? ModelNumber { get; set; }

        [BsonElement("name")]
        public string? Name { get; set; }

        [BsonElement("brand")]
        public string? Brand { get; set; }

        [BsonElement("category")]
        public string? Category { get; set; }

        [BsonElement("price")]
        public double Price { get; set; }

        [BsonElement("imageUrl")]
        [BindNever]
        public string? ImageUrl { get; set; }

        [BsonIgnore]
        [Display(Name = "Product Image")]
        public IFormFile? ImageFile { get; set; }

        [BsonElement("imageDetails")]
        public List<string>? ImageDetails { get; set; }

        [BsonIgnore]
        [Display(Name = "Gallery Images")]
        public List<IFormFile>? ImageDetailFiles { get; set; }

        [BsonElement("specifications")]
        public string? Specifications { get; set; }

        [BsonElement("currentStock")]
        public int CurrentStock { get; set; }

        [BsonElement("stockLimit")]
        public int StockLimit { get; set; }

        [BsonElement("createdAt")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime CreatedAt { get; set; }
    }
}
