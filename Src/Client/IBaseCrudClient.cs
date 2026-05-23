using SqlTraining.Contracts;

namespace SqlTraining.Client;

/// <summary>
/// Универсальный контракт клиента для выполнения CRUD-операций через HTTP.
/// </summary>
/// <typeparam name="TResponse">Тип модели ответа от API.</typeparam>
/// <typeparam name="TCreateRequest">Тип модели запроса на создание сущности.</typeparam>
/// <typeparam name="TUpdateRequest">Тип модели запроса на обновление сущности.</typeparam>
/// <typeparam name="TKey">Тип уникального идентификатора сущности.</typeparam>
public interface IBaseCrudClient<TResponse, TCreateRequest, TUpdateRequest, in TKey>
    where TResponse : class
    where TCreateRequest : class
    where TUpdateRequest : class
{
    /// <summary>
    /// Получает сущность по её уникальному идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Модель сущности или null, если она не найдена (HTTP 404).</returns>
    Task<TResponse?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получает страницу сущностей с заданными параметрами пагинации.
    /// </summary>
    /// <param name="limit">Максимальное количество возвращаемых элементов.</param>
    /// <param name="offset">Количество пропускаемых элементов.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Объект ответа, содержащий список элементов и их общее количество.</returns>
    Task<PageResponse<TResponse>> GetWithPagingAsync(int limit, int offset, CancellationToken cancellationToken = default);

    /// <summary>
    /// Создает новую сущность на сервере.
    /// </summary>
    /// <param name="createRequest">Данные для создания новой сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Модель созданной сущности от сервера.</returns>
    Task<TResponse> CreateAsync(TCreateRequest createRequest, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновляет данные существующей сущности.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой сущности.</param>
    /// <param name="updateRequest">Данные для обновления.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Обновленная модель сущности или null, если она не найдена.</returns>
    Task<TResponse?> UpdateAsync(TKey id, TUpdateRequest updateRequest, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удаляет сущность по её идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    Task DeleteAsync(TKey id, CancellationToken cancellationToken = default);
}
