using MongoDB.Bson.Serialization.Attributes;

namespace NutriFacts.Models
{
    public class Ingredient
    {
        [BsonElement("key")]
        public string Key { get; set; }

        [BsonElement("name")]
        public string Name { get; set; }

        [BsonElement("quantity")]
        public string Quantity { get; set; } // Optional, as not all ingredients have a quantity

        [BsonElement("subIngredients")]
        public List<string> SubIngredients { get; set; } = new(); // Optional, default to empty list if not present

        [BsonElement("description")]
        public string Description { get; set; } // Optional, as not all ingredients have a description
    }
}
