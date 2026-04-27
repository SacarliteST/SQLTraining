using SqlPenitrator.Application;
using SqlPenitrator.Data.Core;

namespace SqlPenitrator.Data.Template;

using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

internal abstract class RepositoryBase<TEntity, TKey> : IBaseRepository<TEntity, TKey>
    where TEntity : class
    where TKey : IEquatable<TKey>
{
    protected readonly SqlTrainingDbContext DatabaseContext;

    protected RepositoryBase(SqlTrainingDbContext databaseContext)
    {
        this.DatabaseContext = databaseContext;
    }

    public virtual Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken)
    {
        return DatabaseContext.Set<TEntity>().FindAsync(new object[] { id }, cancellationToken).AsTask();
    }

    public virtual Task<TEntity?> GetByIdAsync(
        TKey id,
        CancellationToken cancellationToken,
        params Expression<Func<TEntity, object>>[] includes)
    {
        IQueryable<TEntity> query = DatabaseContext.Set<TEntity>();

        if (includes != null)
        {
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
        }

        var keyName = GetPrimaryKeyName();
        return query.FirstOrDefaultAsync(e => EF.Property<TKey>(e, keyName).Equals(id), cancellationToken);
    }

    public virtual Task<PageResult<TEntity>> GetAllAsync(Pagination pagination, CancellationToken cancellationToken)
    {
        return GetAllAsync(pagination, cancellationToken, Array.Empty<Expression<Func<TEntity, object>>>());
    }

    public virtual async Task<PageResult<TEntity>> GetAllAsync(
        Pagination pagination,
        CancellationToken cancellationToken,
        params Expression<Func<TEntity, object>>[] includes)
    {
        IQueryable<TEntity> query = DatabaseContext.Set<TEntity>();

        if (includes != null)
        {
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
        }

        return await ExecutePagedQueryAsync(query, pagination, cancellationToken);
    }

    public Task CreateAsync(TEntity item, CancellationToken cancellationToken)
    {
        DatabaseContext.Set<TEntity>().Add(item);
        return DatabaseContext.SaveChangesAsync(cancellationToken);
    }

    public Task UpdateAsync(TEntity item, CancellationToken cancellationToken)
    {
        DatabaseContext.Update(item);
        return DatabaseContext.SaveChangesAsync(cancellationToken);
    }

    public Task DeleteAsync(TEntity entity, CancellationToken cancellationToken)
    {
        DatabaseContext.Set<TEntity>().Remove(entity);
        return DatabaseContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<PageResult<TEntity>> ExecutePagedQueryAsync(
        IQueryable<TEntity> query,
        Pagination pagination,
        CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        var keyName = GetPrimaryKeyName();

        var items = await query
            .OrderBy(e => EF.Property<object>(e, keyName))
            .Skip(pagination.Offset)
            .Take(pagination.Limit)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return new PageResult<TEntity>(items, totalCount);
    }

    private string GetPrimaryKeyName()
    {
        return DatabaseContext.Model.FindEntityType(typeof(TEntity))
            ?.FindPrimaryKey()
            ?.Properties.Select(x => x.Name)
            .Single() ?? "Id";
    }
}
