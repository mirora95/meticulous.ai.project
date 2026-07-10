using MeticulousErp.Domain.Common;

namespace MeticulousErp.Application.Interfaces;

/// <summary>Generic repository abstraction for aggregate root persistence.</summary>
/// <typeparam name="T">The entity type managed by the repository.</typeparam>
public interface IRepository<T>
    where T : BaseEntity
{
    /// <summary>Retrieves an entity by its identifier.</summary>
    /// <param name="id">The entity identifier.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The entity, or <see langword="null"/> if it does not exist.</returns>
    Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Retrieves every entity of type <typeparamref name="T"/>.</summary>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>A read-only list of all entities.</returns>
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Adds a new entity and persists the change.</summary>
    /// <param name="entity">The entity to add.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns>The persisted entity, including its generated identifier.</returns>
    Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>Updates an existing entity and persists the change.</summary>
    /// <param name="entity">The entity to update.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>Deletes an entity by its identifier and persists the change.</summary>
    /// <param name="id">The identifier of the entity to delete.</param>
    /// <param name="cancellationToken">A token used to cancel the operation.</param>
    /// <returns><see langword="true"/> if an entity was deleted; otherwise <see langword="false"/>.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
