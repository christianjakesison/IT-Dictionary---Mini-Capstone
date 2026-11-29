using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ITDictionary
{
    [BsonIgnoreExtraElements]
    public class Admin
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Salt { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<string> Favorites { get; set; } = new();
        public List<string> RecentlyViewed { get; set; } = new();
    }
}