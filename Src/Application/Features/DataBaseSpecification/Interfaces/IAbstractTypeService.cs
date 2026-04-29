using SqlTraining.Application.Common;
using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.DataBaseSpecification.Interfaces;

/// <summary>
/// Сервис для управления абстрактными типами данных, не зависящими от конкретной СУБД.
/// </summary>
public interface IAbstractTypeService : IBaseCrudService<AbstractType, AbstractTypeDto, AbstractTypeId>
{
    /// <summary>
    /// Создает новый абстрактный тип данных.
    /// </summary>
    /// <param name="command">Команда, содержащая наименование и описание нового типа.</param>
    /// <param name="cancellationToken">Токен отмены асинхронной операции.</param>
    /// <returns>Объект передачи данных (DTO) созданного абстрактного типа.</returns>
    Task<AbstractTypeDto> CreateAsync(CreateAbstractTypeCommand command, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновляет существующий абстрактный тип данных.
    /// </summary>
    /// <param name="command">Команда, содержащая идентификатор обновляемого типа и его новые параметры.</param>
    /// <param name="cancellationToken">Токен отмены асинхронной операции.</param>
    /// <returns>Объект передачи данных (DTO) обновленного абстрактного типа.</returns>
    Task<AbstractTypeDto> UpdateAsync(UpdateAbstractTypeCommand command, CancellationToken cancellationToken = default);
}
