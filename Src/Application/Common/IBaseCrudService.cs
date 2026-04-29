using SqlTraining.Domain.Common;

namespace SqlTraining.Application.Common;

/// <summary>
/// Описывает базовый контракт для CRUD-сервиса, работающего с DTO и строгими идентификаторами.
/// </summary>
/// <typeparam name="TEntity">Тип доменной сущности.</typeparam>
/// <typeparam name="TDto">Тип объекта передачи данных (DTO).</typeparam>
/// <typeparam name="TKey">Тип строго типизированного первичного ключа.</typeparam>
public interface IBaseCrudService<TEntity, TDto, TKey>
    where TEntity : class
    where TKey : IIdentifier
{
    /// <summary>
    /// Возвращает список DTO с поддержкой пагинации.
    /// </summary>
    /// <param name="pagination">Параметры пагинации (отступ и лимит).</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Результат с коллекцией DTO и общим количеством записей.</returns>
    Task<PageResult<TDto>> GetAllAsync(Pagination pagination, CancellationToken cancellationToken = default);

    /// <summary>
    /// Возвращает DTO сущности по ее уникальному идентификатору.
    /// </summary>
    /// <param name="id">Строго типизированный идентификатор сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>DTO найденной сущности.</returns>
    /// <exception cref="Exceptions.EntityNotFoundException">Выбрасывается, если сущность не найдена в БД.</exception>
    Task<TDto> GetByIdAsync(TKey id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удаляет сущность из системы по её идентификатору.
    /// </summary>
    /// <param name="id">Строго типизированный идентификатор удаляемой сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    Task DeleteAsync(TKey id, CancellationToken cancellationToken = default);
}
