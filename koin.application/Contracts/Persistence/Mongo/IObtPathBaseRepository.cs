using expertia.lib.data.nosql.mongodb.Interfaces;

namespace koin.application.Contracts.Persistence.Mongo
{
    public interface IObtPathBaseRepository
    {
        Task<string?> ObtPathBaseAsync(IMongoConnection mongoConnection, CancellationToken cancellationToken = default);
    }
}
