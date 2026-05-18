using OnlineCourses.Infrastructure.Repositories;

namespace OnlineCourses.Infrastructure.Services;

public class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : class
{
    private readonly IRepository<T> _repository;
    private readonly OnlineCoursesContext _context;

    public CrudServiceAsync(IRepository<T> repository, OnlineCoursesContext context)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<bool> CreateAsync(T element)
    {
        if (element is null) throw new ArgumentNullException(nameof(element));
        await _repository.AddAsync(element).ConfigureAwait(false);
        return await SaveAsync().ConfigureAwait(false);
    }

    public Task<T?> ReadAsync(int id) => _repository.GetByIdAsync(id);

    public Task<IEnumerable<T>> ReadAllAsync() => _repository.GetAllAsync();

    public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        if (page < 1) throw new ArgumentOutOfRangeException(nameof(page));
        if (amount < 1) throw new ArgumentOutOfRangeException(nameof(amount));

        var all = await _repository.GetAllAsync().ConfigureAwait(false);
        return all.Skip((page - 1) * amount).Take(amount).ToList();
    }

    public async Task<bool> UpdateAsync(T element)
    {
        if (element is null) throw new ArgumentNullException(nameof(element));
        await _repository.Update(element).ConfigureAwait(false);
        return await SaveAsync().ConfigureAwait(false);
    }

    public async Task<bool> RemoveAsync(T element)
    {
        if (element is null) throw new ArgumentNullException(nameof(element));
        await _repository.Delete(element).ConfigureAwait(false);
        return await SaveAsync().ConfigureAwait(false);
    }

    public async Task<bool> SaveAsync()
    {
        try
        {
            await _context.SaveChangesAsync().ConfigureAwait(false);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
