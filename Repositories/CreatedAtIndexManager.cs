using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Twitch.Shared.Configurations;

namespace Twitch.Shared.Repositories
{
    public class CreatedAtIndexManager<TypeDocument>(MongoClientProvider mongoClientProvider, IOptions<MongoConfig> mongoConfig)
    {
        private readonly IMongoCollection<TypeDocument> _collection = mongoClientProvider.GetTypedCollection<TypeDocument>(mongoConfig.Value.CollectionName);

        public async Task EnsureCreatedAtIndexAsync(string documentKey, string indexName)
        {
            var indexKeys = Builders<TypeDocument>.IndexKeys.Ascending(documentKey);
            var options = new CreateIndexOptions { Name = indexName };
            var model = new CreateIndexModel<TypeDocument>(indexKeys, options);

            await _collection.Indexes.CreateOneAsync(model);
        }
    }
}
