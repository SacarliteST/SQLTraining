using SqlTraining.Application.Common;
using SqlTraining.Application.Features.Queries.Commands;
using SqlTraining.Application.Features.Queries.DTOs;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.Queries.Interfaces;

/// <summary>
/// Интерфейс сервиса управления эталонными запросами.
/// </summary>
public interface ISqlQueryService : IBaseCrudService<SqlQuery, SqlQueryDto, SqlQueryId>
{
    /// <summary>
    /// Создает новый эталонный SQL-запрос.
    /// </summary>
    /// <param name="command">Команда с данными для создания запроса.</param>
    /// <param name="ct">Токен отмены асинхронной операции.</param>
    /// <returns>DTO созданного эталонного запроса.</returns>
    Task<SqlQueryDto> CreateAsync(CreateSqlQueryCommand command, CancellationToken ct = default);

    /// <summary>
    /// Обновляет текст или правила валидации существующего эталонного SQL-запроса.
    /// </summary>
    /// <param name="command">Команда с обновленными данными запроса.</param>
    /// <param name="ct">Токен отмены асинхронной операции.</param>
    Task UpdateAsync(UpdateSqlQueryCommand command, CancellationToken ct = default);
}
