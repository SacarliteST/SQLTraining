using SqlTraining.Application.Common;
using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.DataBaseSpecification.Interfaces;

/// <summary>
/// Сервис для управления справочником систем управления базами данных (СУБД).
/// </summary>
public interface IDbmsDictionaryService : IBaseCrudService<DbmsDictionary, DbmsDictionaryDto, DbmsDictionaryId>
{
    /// <summary>
    /// Создает новую запись СУБД.
    /// </summary>
    /// <param name="command">Команда с данными для создания записи о новой СУБД.</param>
    /// <param name="cancellationToken">Токен отмены асинхронной операции.</param>
    /// <returns>DTO созданной записи СУБД.</returns>
    Task<DbmsDictionaryDto> CreateAsync(CreateDbmsDictionaryCommand command, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновляет существующую запись СУБД.
    /// </summary>
    /// <param name="command">Команда с обновленными данными СУБД.</param>
    /// <param name="cancellationToken">Токен отмены асинхронной операции.</param>
    /// <returns>DTO обновленной записи СУБД.</returns>
    Task<DbmsDictionaryDto> UpdateAsync(UpdateDbmsDictionaryCommand command, CancellationToken cancellationToken = default);
}
