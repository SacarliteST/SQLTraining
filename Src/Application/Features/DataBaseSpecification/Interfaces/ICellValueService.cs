using SqlTraining.Application.Common;
using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.DataBaseSpecification.Interfaces;

/// <summary>
/// Сервис для управления значениями ячеек (EAV).
/// </summary>
public interface ICellValueService : IBaseCrudService<CellValue, CellValueDto, CellValueId>
{
    /// <summary>
    /// Создаёт новое значение ячейки.
    /// </summary>
    /// <param name="command">Данные для создания.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>DTO созданной ячейки.</returns>
    Task<CellValueDto> CreateAsync(CreateCellValueCommand command, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновляет значение существующей ячейки.
    /// </summary>
    /// <param name="command">Данные для обновления.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task UpdateAsync(UpdateCellValueCommand command, CancellationToken cancellationToken = default);
}
