using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using JobHubCQRS.Common.Domains;

namespace JobHubCQRS.Common.Repositories;

/// <summary>
/// Repository gộp — kế thừa cả Query lẫn Command.
/// Dùng khi 1 feature Repository cần cả đọc và ghi.
/// Nếu chỉ cần đọc: kế thừa RepositoryQueryBase.
/// Nếu chỉ cần ghi: kế thừa RepositoryCommandBase.
/// </summary>
public abstract class EfRepository<TEntity, TKey, TContext>
    : IRepositoryQueryBase<TEntity, TKey>, IRepositoryCommandBase<TEntity, TKey>
    where TEntity : class, IDomainEntity<TKey>
    where TContext : DbContext
{
    protected readonly TContext Context;
    private readonly DbSet<TEntity> _dbSet;

    protected EfRepository(TContext context)
    {
        Context = context;
        _dbSet = context.Set<TEntity>();
    }

    // ===== QUERY =====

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

    // ===== COMMAND =====

    public void Add(TEntity entity) => _dbSet.Add(entity);
    public void AddMultiple(IEnumerable<TEntity> entities) => _dbSet.AddRange(entities);

    public void Update(TEntity entity) => _dbSet.Update(entity);
    public void UpdateMultiple(IEnumerable<TEntity> entities) => _dbSet.UpdateRange(entities);

    public void Remove(TEntity entity) => _dbSet.Remove(entity);
    public void RemoveMultiple(IEnumerable<TEntity> entities) => _dbSet.RemoveRange(entities);

    public async Task RemoveAsync(TKey id, CancellationToken cancellationToken = default)
    {
        var entity = await FindByIdAsync(id, cancellationToken);
        if (entity is not null) Remove(entity);
    }
}