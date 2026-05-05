using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using JobHubCQRS.Common.Domains;

namespace JobHubCQRS.Common.Repositories;

/// <summary>
/// Base class thuần ghi (WRITE-ONLY).
/// Command Handler kế thừa class này hoặc inject IRepositoryCommandBase.
/// Không có phương thức đọc — bắt buộc dùng UnitOfWork để SaveChanges.
/// </summary>
public abstract class RepositoryCommandBase<TEntity, TKey, TContext>
    : IRepositoryCommandBase<TEntity, TKey>
    where TEntity : class, IDomainEntity<TKey>
    where TContext : DbContext
{
    private readonly DbSet<TEntity> _dbSet;

    // Inject context để RemoveAsync có thể tìm entity
    private readonly RepositoryQueryBase<TEntity, TKey, TContext> _queryBase;

    protected RepositoryCommandBase(TContext context)
    {
        _dbSet = context.Set<TEntity>();
        // Dùng internal query helper để tìm entity khi Remove theo ID
        _queryBase = new InternalQueryHelper(context);
    }

    public void Add(TEntity entity) => _dbSet.Add(entity);
    public void AddMultiple(IEnumerable<TEntity> entities) => _dbSet.AddRange(entities);

    public void Update(TEntity entity) => _dbSet.Update(entity);
    public void UpdateMultiple(IEnumerable<TEntity> entities) => _dbSet.UpdateRange(entities);

    public void Remove(TEntity entity) => _dbSet.Remove(entity);
    public void RemoveMultiple(IEnumerable<TEntity> entities) => _dbSet.RemoveRange(entities);

    public async Task RemoveAsync(TKey id, CancellationToken cancellationToken = default)
    {
        var entity = await _queryBase.FindByIdAsync(id, cancellationToken);
        if (entity is not null) Remove(entity);
    }

    // Helper nội bộ để tránh circular dependency
    private class InternalQueryHelper(TContext ctx)
        : RepositoryQueryBase<TEntity, TKey, TContext>(ctx);
}
