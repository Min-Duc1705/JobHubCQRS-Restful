using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using JobHubCQRS.Common.Domains;

namespace JobHubCQRS.Common.Repositories;

/// <summary>
/// Base class thuần đọc (READ-ONLY).
/// Query Handler kế thừa class này hoặc inject IRepositoryQueryBase.
/// Không có SaveChanges — không thể ghi dữ liệu.
/// </summary>
public abstract class RepositoryQueryBase<TEntity, TKey, TContext>
    : IRepositoryQueryBase<TEntity, TKey>
    where TEntity : class, IDomainEntity<TKey>
    where TContext : DbContext
{
    private readonly DbSet<TEntity> _dbSet;

    protected RepositoryQueryBase(TContext context)
    {
        _dbSet = context.Set<TEntity>();
    }

    public IQueryable<TEntity> FindAll(
        bool trackChanges = false,
        params Expression<Func<TEntity, object>>[] includeProperties)
    {
        IQueryable<TEntity> query = trackChanges
            ? _dbSet
            : _dbSet.AsNoTracking();

        return includeProperties.Aggregate(query,
            (current, include) => current.Include(include));
    }

    public IQueryable<TEntity> FindByCondition(
        Expression<Func<TEntity, bool>> predicate,
        bool trackChanges = false,
        params Expression<Func<TEntity, object>>[] includeProperties)
        => FindAll(trackChanges, includeProperties).Where(predicate);

    public async Task<TEntity?> FindByIdAsync(
        TKey id,
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, object>>[] includeProperties)
        => await FindAll(false, includeProperties)
            .SingleOrDefaultAsync(e => e.Id!.Equals(id), cancellationToken);

    public async Task<TEntity?> FindSingleAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, object>>[] includeProperties)
    {
        var query = FindAll(false, includeProperties);
        return predicate is null
            ? await query.SingleOrDefaultAsync(cancellationToken)
            : await query.SingleOrDefaultAsync(predicate, cancellationToken);
    }
}
