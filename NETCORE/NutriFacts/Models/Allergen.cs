using MongoDB.Bson.Serialization.Attributes;

namespace NutriFacts.Models
{
    public class Allergen
    {
        [BsonElement("key")]
        public string Key { get; set; }

        [BsonElement("value")]
        public List<string> Value { get; set; } = new();
    }
}
