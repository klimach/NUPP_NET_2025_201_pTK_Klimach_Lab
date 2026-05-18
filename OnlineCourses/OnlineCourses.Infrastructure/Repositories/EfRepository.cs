using Microsoft.EntityFrameworkCore;

namespace OnlineCourses.Infrastructure.Repositories;

public class EfRepository<T> : IRepository<T> where T : class
{
    private readonly OnlineCoursesContext _context;
    private readonly DbSet<T> _set;

    public EfRepository(OnlineCoursesContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _set = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id).ConfigureAwait(false);

    public async Task<IEnumerable<T>> GetAllAsync() => await _set.AsNoTracking().ToListAsync().ConfigureAwait(false);

    public async Task AddAsync(T entity)
    {
        if (entity is null) throw new ArgumentNullException(nameof(entity));
        await _set.AddAsync(entity).ConfigureAwait(false);
    }

    public Task Update(T entity)
    {
        if (entity is null) throw new ArgumentNullException(nameof(entity));
        _set.Update(entity);
        return Task.CompletedTask;
    }

    public Task Delete(T entity)
    {
        if (entity is null) throw new ArgumentNullException(nameof(entity));
        _set.Remove(entity);
        return Task.CompletedTask;
    }
}
