using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace NutriFacts.Models
{
    public class ProductOption
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } // Maps the "_id" field in MongoDB

        [BsonElement("key")]
        public string Key { get; set; } // Maps the "key" field

        [BsonElement("text")]
        public string Text { get; set; } // Maps the "text" field

        [BsonElement("value")]
        public string Value { get; set; } // Maps the "value" field

        [BsonElement("category")]
        public string Category { get; set; } // Maps the "category" field
    }
}
