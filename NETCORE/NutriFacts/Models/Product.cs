using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace NutriFacts.Models
{
    [BsonIgnoreExtraElements]
    public class Product
    {
       
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; } // MongoDB ObjectId

        [BsonElement("name")]
        public string Name { get; set; }

        [BsonElement("key")]
        public string Key { get; set; }

        [BsonElement("category")]
        public string Category { get; set; }

        [BsonElement("ingredients")]
        public List<Ingredient>? Ingredients { get; set; } = new();

        [BsonElement("added_flavours")]
        public AddedFlavour? AddedFlavours { get; set; }

        [BsonElement("allergens")]
        public List<Allergen>? Allergens { get; set; } = new();
    
    }
}
