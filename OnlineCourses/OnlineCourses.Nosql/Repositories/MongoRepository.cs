using MongoDB.Driver;
using OnlineCourses.Infrastructure.Repositories;
using OnlineCourses.Nosql.Documents;

namespace OnlineCourses.Nosql.Repositories;

public class MongoRepository<T> : IRepository<T> where T : MongoDocument
{
    private readonly IMongoCollection<T> _collection;

    public MongoRepository(IMongoCollection<T> collection)
    {
        _collection = collection ?? throw new ArgumentNullException(nameof(collection));
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        var cursor = await _collection.FindAsync(Builders<T>.Filter.Eq(d => d.Id, id)).ConfigureAwait(false);
        return await cursor.FirstOrDefaultAsync().ConfigureAwait(false);
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        var cursor = await _collection.FindAsync(Builders<T>.Filter.Empty).ConfigureAwait(false);
        return await cursor.ToListAsync().ConfigureAwait(false);
    }

    public async Task AddAsync(T entity)
    {
        if (entity is null) throw new ArgumentNullException(nameof(entity));
        if (entity.Id == 0)
            entity.Id = await GetNextIdAsync().ConfigureAwait(false);
        await _collection.InsertOneAsync(entity).ConfigureAwait(false);
    }

    public Task Update(T entity)
    {
        if (entity is null) throw new ArgumentNullException(nameof(entity));
        var filter = Builders<T>.Filter.Eq(d => d.Id, entity.Id);
        return _collection.ReplaceOneAsync(filter, entity, new ReplaceOptions { IsUpsert = false });
    }

    public Task Delete(T entity)
    {
        if (entity is null) throw new ArgumentNullException(nameof(entity));
        var filter = Builders<T>.Filter.Eq(d => d.Id, entity.Id);
        return _collection.DeleteOneAsync(filter);
    }

    private async Task<int> GetNextIdAsync()
    {
        var sort = Builders<T>.Sort.Descending(d => d.Id);
        var cursor = await _collection.Find(Builders<T>.Filter.Empty).Sort(sort).Limit(1).ToCursorAsync().ConfigureAwait(false);
        var last = await cursor.FirstOrDefaultAsync().ConfigureAwait(false);
        return (last?.Id ?? 0) + 1;
    }
}
