using Microsoft.EntityFrameworkCore;
using Web_Project.Models;

namespace Web_Project.Repositories;

public sealed class Repository<T>(ApplicationDbContext db) : IRepository<T> where T : class
{
    private readonly DbSet<T> _entities = db.Set<T>();

    public async Task<T?> GetByIdAsync(object id, CancellationToken cancellationToken = default) =>
        await _entities.FindAsync([id], cancellationToken);

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _entities.AsNoTracking().ToListAsync(cancellationToken);

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default) =>
        await _entities.AddAsync(entity, cancellationToken);

    public void Update(T entity) => _entities.Update(entity);

    public void Remove(T entity) => _entities.Remove(entity);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
