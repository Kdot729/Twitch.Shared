using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Twitch.Shared.Configurations;

namespace Twitch.Shared.Repositories
{
    public class CreatedAtIndexManager(MongoClientProvider mongoClientProvider, IOptions<MongoConfig> mongoConfig)
    {
    private readonly IMongoCollection<BsonDocument> _collection = mongoClientProvider.GetBsonCollection(mongoConfig.Value.CollectionName);

        public async Task EnsureCreatedAtIndexAsync()
        {
            var indexKeys = Builders<BsonDocument>.IndexKeys.Ascending("created_at");
            var options = new CreateIndexOptions { Name = "createdAt_index" };
            var model = new CreateIndexModel<BsonDocument>(indexKeys, options);

            await _collection.Indexes.CreateOneAsync(model);
        }
    }
}
