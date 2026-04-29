using SqlTraining.Application.Common;
using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.DataBaseSpecification.Interfaces;

/// <summary>
/// Интерфейс сервиса настройки маппинга типов данных.
/// </summary>
public interface ITypeMappingService : IBaseCrudService<TypeMapping, TypeMappingDto, TypeMappingId>
{
    /// <summary>
    /// Создает новое правило сопоставления типов.
    /// </summary>
    /// <param name="command">Команда с данными для создания маппинга.</param>
    /// <param name="ct">Токен отмены асинхронной операции.</param>
    /// <returns>DTO созданного правила маппинга.</returns>
    Task<TypeMappingDto> CreateAsync(CreateTypeMappingCommand command, CancellationToken ct = default);

    /// <summary>
    /// Обновляет статус маппинга (например, IsDefault).
    /// </summary>
    /// <param name="command">Команда с обновленными данными маппинга.</param>
    /// <param name="ct">Токен отмены асинхронной операции.</param>
    Task UpdateAsync(UpdateTypeMappingCommand command, CancellationToken ct = default);
}
