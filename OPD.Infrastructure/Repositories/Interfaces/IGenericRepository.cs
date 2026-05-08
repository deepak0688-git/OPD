using System.Linq.Expressions;

namespace OPD.Infrastructure.Repositories.Interfaces;

/// <summary>
/// Defines shared generic asynchronous CRUD operations.
/// </summary>
public interface IGenericRepository<T>
    where T : class
{
    /// <summary>
    /// Returns all entities.
    /// </summary>
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns an entity by primary key.
    /// </summary>
    Task<T?> GetByIdAsync(object id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new entity.
    /// </summary>
    Task AddAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing entity.
    /// </summary>
    void Update(T entity);

    /// <summary>
    /// Deletes an existing entity.
    /// </summary>
    void Delete(T entity);

    /// <summary>
    /// Persists changes asynchronously.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if any entity matches the provided predicate.
    /// </summary>
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
}
