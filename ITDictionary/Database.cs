using MongoDB.Bson;
using MongoDB.Driver;

namespace ITDictionary
{
    public static class Database
    {
        private static readonly IMongoDatabase db =
            new MongoClient("mongodb://localhost:27017/?serverSelectionTimeoutMS=3000").GetDatabase("ITDictionary");

        public static IMongoCollection<Term> Terms => db.GetCollection<Term>("terms");

        public static IMongoCollection<Admin> Admins => db.GetCollection<Admin>("admins");

        public static IMongoCollection<Admin> Users => db.GetCollection<Admin>("users");

        public static bool CanConnect()
        {
            try
            {
                db.RunCommand<BsonDocument>(new BsonDocument("ping", 1));
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}