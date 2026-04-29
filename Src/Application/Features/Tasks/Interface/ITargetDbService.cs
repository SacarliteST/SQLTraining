using SqlTraining.Application.Common;
using SqlTraining.Application.Features.Tasks.Commands;
using SqlTraining.Application.Features.Tasks.DTOs;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.Tasks.Interface;

/// <summary>
/// Интерфейс сервиса управления целевыми базами данных.
/// </summary>
public interface ITargetDbService : IBaseCrudService<TargetDb, TargetDbDto, TargetDbId>
{
    /// <summary>
    /// Регистрирует новую песочницу.
    /// </summary>
    /// <param name="command">Команда с данными для регистрации новой БД.</param>
    /// <param name="ct">Токен отмены асинхронной операции.</param>
    /// <returns>DTO зарегистрированной песочницы.</returns>
    Task<TargetDbDto> CreateAsync(CreateTargetDbCommand command, CancellationToken ct = default);

    /// <summary>
    /// Обновляет параметры существующей песочницы.
    /// </summary>
    /// <param name="command">Команда с новыми параметрами БД.</param>
    /// <param name="ct">Токен отмены асинхронной операции.</param>
    Task UpdateAsync(UpdateTargetDbCommand command, CancellationToken ct = default);
}
