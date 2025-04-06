using MongoDB.Driver;
using MongoDB.Bson;
using Microsoft.Extensions.Options;
using Twitch.Shared.Configurations;

namespace Twitch.Shared.Repositories
{
    public class MongoClientProvider
    {
        private readonly IMongoDatabase _database;

        public MongoClientProvider(IOptions<MongoConfig> mongoConfig)
        {
            var _mongoConfig = mongoConfig.Value;
            var client = new MongoClient(_mongoConfig.ConnectionString);
            _database = client.GetDatabase(_mongoConfig.DatabaseName);
        }

        public IMongoCollection<BsonDocument> GetBsonCollection(string collectionName)
        {
            return _database.GetCollection<BsonDocument>(collectionName);
        }

        public IMongoCollection<CollectionDTO> GetTypedCollection<CollectionDTO>(string collectionName)
        {
            return _database.GetCollection<CollectionDTO>(collectionName);
        }
    }
}
