using MongoDB.Bson;
using MongoDB.Driver;

namespace ITDictionary
{
    public static class Database
    {
        private static readonly IMongoDatabase db =
            new MongoClient("mongodb://localhost:27017/?serverSelectionTimeoutMS=3000").GetDatabase("ITDictionary");

        public static IMongoCollection<Term> Terms => db.GetCollection<Term>("terms");

        public static IMongoCollection<Term> DeletedTerms => db.GetCollection<Term>("deleted_terms");

        public static IMongoCollection<Admin> Admins => db.GetCollection<Admin>("admins");

        public static IMongoCollection<Admin> Users => db.GetCollection<Admin>("users");

        public static IMongoCollection<QuizResult> QuizResults => db.GetCollection<QuizResult>("quiz_results");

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

        public static void EnsureDefaultAdmin()
        {
            if (Admins.CountDocuments(FilterDefinition<Admin>.Empty) > 0) return;

            string salt = PasswordHelper.CreateSalt();
            Admins.InsertOne(new Admin
            {
                Username = "admin",
                Salt = salt,
                PasswordHash = PasswordHelper.Hash("Admin@2026", salt)
            });
        }
    }
}