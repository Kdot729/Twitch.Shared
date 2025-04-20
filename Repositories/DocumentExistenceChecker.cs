using MongoDB.Driver;
using Microsoft.Extensions.Options;
using Twitch.Shared.Configurations;
using System.Linq.Expressions;

namespace Twitch.Shared.Repositories
{
    public class DocumentExistenceChecker<TypeDocument>(MongoClientProvider mongoClientProvider, IOptions<MongoConfig> mongoConfig)
    {
        private readonly IMongoCollection<TypeDocument> _collection = mongoClientProvider.GetTypedCollection<TypeDocument>(mongoConfig.Value.CollectionName);

        public async Task<bool> DocumentExistsAsync<TypeField>(Expression<Func<TypeDocument, TypeField>> fieldSelector, TypeField value)
        {
            var filter = Builders<TypeDocument>.Filter.Eq(fieldSelector, value);

            return await _collection.Find(filter).AnyAsync();
        }
    }
}
