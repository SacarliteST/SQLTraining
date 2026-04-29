using System.Linq.Expressions;
using SqlTraining.Domain.Common;

namespace SqlTraining.Application.Common;

public interface IBaseRepository<TEntity, TEntityId>
    where TEntity : class, IEntity<TEntityId>
    where TEntityId : IIdentifier
{
    Task<TEntity?> GetFirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает постраничный список сущностей и их общее количество.
    /// Выполняется на стороне БД.
    /// </summary>
    /// <param name="offset">Количество пропускаемых записей.</param>
    /// <param name="limit">Количество возвращаемых записей.</param>
    /// <param name="predicate">Условие фильтрации (опционально).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Кортеж из списка сущностей и их общего количества.</returns>
    Task<(IReadOnlyList<TEntity> Items, int TotalCount)> GetAllAsync(
        int offset,
        int limit,
        Expression<Func<TEntity, bool>>? predicate = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TEntity>> GetOrderedByIdsAsync(IReadOnlyList<TEntityId> entityIds, CancellationToken cancellationToken);

    Task UpdateAsync(TEntity entity, CancellationToken cancellationToken);

    Task UpdateRangeAsync(IReadOnlyList<TEntity> entities, CancellationToken cancellationToken);

    Task AddAsync(TEntity entity, CancellationToken cancellationToken);

    Task AddRangeAsync(IReadOnlyList<TEntity> entities, CancellationToken cancellationToken);

    Task RemoveAsync(TEntity entity, CancellationToken cancellationToken);

    Task RemoveRangeAsync(IReadOnlyList<TEntity> entities, CancellationToken cancellationToken);
}
