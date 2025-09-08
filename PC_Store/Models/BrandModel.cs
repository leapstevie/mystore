using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace PC_Store.Models
{
    [BsonIgnoreExtraElements] 
    public class BrandModel
    {
        [BsonId] 
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("name")] 
        public string Name { get; set; }

        [BsonElement("createdAt")] 
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime CreatedAt { get; set; }
    }
}