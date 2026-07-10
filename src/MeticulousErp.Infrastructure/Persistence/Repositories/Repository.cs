using MeticulousErp.Application.Interfaces;
using MeticulousErp.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace MeticulousErp.Infrastructure.Persistence.Repositories;

/// <summary>Generic EF Core repository implementation.</summary>
/// <typeparam name="T">The entity type managed by the repository.</typeparam>
public class Repository<T> : IRepository<T>
    where T : BaseEntity
{
    /// <summary>The database context.</summary>
    protected AppDbContext Context { get; }

    /// <summary>The entity set for <typeparamref name="T"/>.</summary>
    protected DbSet<T> Set => Context.Set<T>();

    /// <summary>Initializes a new instance of the <see cref="Repository{T}"/> class.</summary>
    /// <param name="context">The database context.</param>
    public Repository(AppDbContext context) => Context = context;

    /// <inheritdoc />
    public virtual async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await Set.FindAsync([id], cancellationToken);

    /// <inheritdoc />
    public virtual async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await Set.AsNoTracking().ToListAsync(cancellationToken);

    /// <inheritdoc />
    public virtual async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await Set.AddAsync(entity, cancellationToken);
        await Context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    /// <inheritdoc />
    public virtual async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        Set.Update(entity);
        await Context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public virtual async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await Set.FindAsync([id], cancellationToken);
        if (entity is null)
            return false;

        Set.Remove(entity);
        await Context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
