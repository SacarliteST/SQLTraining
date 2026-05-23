using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SqlTraining.Application.Common;
using SqlTraining.Data.Extension;
using SqlTraining.Domain.Common;

namespace SqlTraining.Data;

internal class RepositoryBase<TContext, TEntity, TEntityId> : IBaseRepository<TEntity, TEntityId>
    where TContext : DbContext
    where TEntity : class, IEntity<TEntityId>
    where TEntityId : IIdentifier
{
    protected readonly TContext Context;
    protected readonly DbSet<TEntity> DbSet;

    public RepositoryBase(
        TContext context)
    {
        Context = context;
        DbSet = context.Set<TEntity>();
    }

    public Task<TEntity?> GetFirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken)
    {
        return Read().FirstOrDefaultAsync(predicate, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<(IReadOnlyList<TEntity> Items, int TotalCount)> GetAllAsync(
        int offset,
        int limit,
        Expression<Func<TEntity, bool>>? predicate = null,
        CancellationToken cancellationToken = default)
    {
        var query = Read();

        if (predicate != null)
        {
            query = query.Where(predicate);
        }

        var totalCount = await query.CountAsync(cancellationToken).ConfigureAwait(false);

        var items = await query
            .Skip(offset)
            .Take(limit)
            .ToReadOnlyListAsync(cancellationToken)
            .ConfigureAwait(false);

        return (items, totalCount);
    }

    public Task<IReadOnlyList<TEntity>> GetOrderedByIdsAsync(IReadOnlyList<TEntityId> entityIds, CancellationToken cancellationToken)
    {
        if (!entityIds.Any())
        {
            return Empty.List<TEntity>().AsTask();
        }

        var entityIdsList = entityIds.ToList();
        return Read()
            .Where(entity => entityIdsList.Contains(entity.Id))
            .OrderBy(entity => entityIdsList.IndexOf(entity.Id))
            .ToReadOnlyListAsync(cancellationToken);
    }

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await DbSet.AddAsync(entity, cancellationToken).ConfigureAwait(false);
    }

    public async Task AddRangeAsync(IReadOnlyList<TEntity> entities, CancellationToken cancellationToken)
    {
        if (!entities.Any())
        {
            return;
        }

        await DbSet.AddRangeAsync(entities, cancellationToken).ConfigureAwait(false);
      }

    public Task RemoveAsync(TEntity entity, CancellationToken cancellationToken)
    {
        DbSet.Remove(entity);
        return Task.CompletedTask;
     }

    public Task RemoveRangeAsync(IReadOnlyList<TEntity> entities, CancellationToken cancellationToken)
    {
        if (!entities.Any())
        {
            return Task.CompletedTask;
        }

        DbSet.RemoveRange(entities);
        return Context.SaveChangesAsync(cancellationToken);
    }

    public Task UpdateAsync(TEntity entity, CancellationToken cancellationToken)
    {
        DbSet.Update(entity);
        return Task.CompletedTask;
    }

    public Task UpdateRangeAsync(IReadOnlyList<TEntity> entities, CancellationToken cancellationToken)
    {
        if (!entities.Any())
        {
            return Task.CompletedTask;
        }

        DbSet.UpdateRange(entities);
        return Task.CompletedTask;
    }

    protected IQueryable<TEntity> Read() => DbSet.AsQueryable();
}
