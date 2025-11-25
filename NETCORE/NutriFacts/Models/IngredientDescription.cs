using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace NutriFacts.Models
{
    public class IngredientDescription
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } // Maps the "_id" field in MongoDB

        [BsonElement("key")]
        public string Key { get; set; } 

        [BsonElement("description")]
        public string Description { get; set; } 
    }
}
