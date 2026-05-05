using JobHubCQRS.Common.Domains;

namespace JobHubCQRS.Common.Repositories;

/// <summary>
/// Interface thuần ghi — Command Handler inject cái này
/// Không kế thừa IRepositoryQueryBase → tách biệt hoàn toàn
/// </summary>
public interface IRepositoryCommandBase<TEntity, TKey>
    where TEntity : class, IDomainEntity<TKey>
{
    void Add(TEntity entity);
    void AddMultiple(IEnumerable<TEntity> entities);

    void Update(TEntity entity);
    void UpdateMultiple(IEnumerable<TEntity> entities);

    void Remove(TEntity entity);
    void RemoveMultiple(IEnumerable<TEntity> entities);
    Task RemoveAsync(TKey id, CancellationToken cancellationToken = default);
}