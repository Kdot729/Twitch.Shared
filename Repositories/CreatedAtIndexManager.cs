using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Twitch.Shared.Configurations;

namespace Twitch.Shared.Repositories
{
    public class CreatedAtIndexManager<TypeDocument>(MongoClientProvider mongoClientProvider, IOptions<MongoConfig> mongoConfig)
    {
        private readonly IMongoCollection<TypeDocument> _collection = mongoClientProvider.GetTypedCollection<TypeDocument>(mongoConfig.Value.CollectionName);

        public async Task EnsureCreatedAtIndexAsync()
        {
            var indexKeys = Builders<TypeDocument>.IndexKeys.Ascending("created_at");
            var options = new CreateIndexOptions { Name = "createdAt_index" };
            var model = new CreateIndexModel<TypeDocument>(indexKeys, options);

            await _collection.Indexes.CreateOneAsync(model);
        }
    }
}
