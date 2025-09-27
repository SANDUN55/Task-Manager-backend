using MongoDB.Driver;
using System.Configuration;

namespace TaskManagerApi.Data
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext()
        {
            var connectionString = ConfigurationManager.AppSettings["MongoConnection"];
            var databaseName = ConfigurationManager.AppSettings["MongoDbDatabaseName"];

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new ConfigurationErrorsException("MongoConnection is missing or empty in Web.config <appSettings>.");
            }
            if (string.IsNullOrEmpty(databaseName))
            {
                throw new ConfigurationErrorsException("MongoDbDatabaseName is missing or empty in Web.config <appSettings>.");
            }

            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }

        public IMongoCollection<T> GetCollection<T>(string collectionName)
        {
            return _database.GetCollection<T>(collectionName);
        }
    }
}