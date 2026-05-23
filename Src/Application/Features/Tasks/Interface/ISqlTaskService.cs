using SqlTraining.Application.Common;
using SqlTraining.Application.Features.Tasks.Commands;
using SqlTraining.Application.Features.Tasks.DTOs;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.Tasks.Interface;

/// <summary>
/// Описывает контракт сервиса для управления заданиями SQL-тренажера.
/// </summary>
public interface ISqlTaskService : IBaseCrudService<SqlTask, SqlTaskDto, SqlTaskId>
{
    /// <summary>
    /// Создает новое задание на основе команды.
    /// </summary>
    /// <param name="command">Команда с данными для создания.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>DTO созданного задания.</returns>
    Task<SqlTaskDto> CreateAsync(CreateSqlTaskCommand command, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновляет существующее задание на основе команды.
    /// </summary>
    /// <param name="command">Команда с обновленными данными.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task UpdateAsync(UpdateSqlTaskCommand command, CancellationToken cancellationToken = default);
}
