using MongoDB.Bson.Serialization.Attributes;

namespace NutriFacts.Models
{
    public class AddedFlavour
    {
        [BsonElement("type")]
        public string Type { get; set; }

        [BsonElement("flavours")]
        public List<string> Flavours { get; set; } = new();
    }
}
