using SqlTraining.Application.Common;
using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.DataBaseSpecification.Interfaces;

/// <summary>Интерфейс сервиса управления физическими типами данных.</summary>
public interface IPhysicalTypeService : IBaseCrudService<PhysicalType, PhysicalTypeDto, PhysicalTypeId>
{
    /// <summary>
    /// Создает новый физический тип.
    /// </summary>
    /// <param name="command">Данные для создания физического типа.</param>
    /// <param name="ct">Токен отмены асинхронной операции.</param>
    /// <returns>DTO созданного физического типа.</returns>
    Task<PhysicalTypeDto> CreateAsync(CreatePhysicalTypeCommand command, CancellationToken ct = default);

    /// <summary>
    /// Обновляет данные физического типа.
    /// </summary>
    /// <param name="command">Данные для обновления физического типа.</param>
    /// <param name="ct">Токен отмены асинхронной операции.</param>
    Task UpdateAsync(UpdatePhysicalTypeCommand command, CancellationToken ct = default);
}
