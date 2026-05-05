using System.Linq.Expressions;
using JobHubCQRS.Common.Domains;

namespace JobHubCQRS.Common.Repositories;

/// <summary>
/// Interface thuần đọc — Query Handler inject cái này
/// </summary>
public interface IRepositoryQueryBase<TEntity, TKey>
    where TEntity : class, IDomainEntity<TKey>
{
    IQueryable<TEntity> FindAll(
        bool trackChanges = false,
        params Expression<Func<TEntity, object>>[] includeProperties);

    IQueryable<TEntity> FindByCondition(
        Expression<Func<TEntity, bool>> predicate,
        bool trackChanges = false,
        params Expression<Func<TEntity, object>>[] includeProperties);

    Task<TEntity?> FindByIdAsync(
        TKey id,
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, object>>[] includeProperties);

    Task<TEntity?> FindSingleAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, object>>[] includeProperties);
}