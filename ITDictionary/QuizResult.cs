using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ITDictionary
{
    [BsonIgnoreExtraElements]
    public class QuizResult
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        public string Username { get; set; } = "";
        public int Score { get; set; }
        public int Total { get; set; }
        public DateTime TakenAt { get; set; } = DateTime.Now;
    }
}