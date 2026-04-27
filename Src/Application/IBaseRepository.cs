using System.Linq.Expressions;

namespace SqlPenitrator.Application;

/// <summary>
/// Базовый репозиторий
/// </summary>
public interface IBaseRepository<TEntity, TKey>
{
    /// <summary>
    /// Добавление сущности в хранилище
    /// </summary>
    Task CreateAsync(TEntity item, CancellationToken cancellationToken = default);

    /// <summary>
    /// Добавление сущности в хранилище
    /// </summary>
    Task UpdateAsync(TEntity item, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получение сущности по ключу
    /// </summary>
    Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удаляет сущность
    /// </summary>
    Task DeleteAsync(TEntity entity, CancellationToken cancellationToken = default);


    /// <summary>
    /// Получение всех элементов с пагинацией
    /// </summary>
    Task<PageResult<TEntity>> GetAllAsync(Pagination pagination, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получение всех элементов с жадной загрузкой (Expression) и пагинацией
    /// </summary>
    Task<PageResult<TEntity>> GetAllAsync(
        Pagination pagination,
        CancellationToken cancellationToken,
        params Expression<Func<TEntity, object>>[] includes);

    /// <summary>
    /// Получение сущности с жадной загрузкой (через Expression)
    /// </summary>
    Task<TEntity?> GetByIdAsync(
        TKey id,
        CancellationToken cancellationToken,
        params Expression<Func<TEntity, object>>[] includes);
}
