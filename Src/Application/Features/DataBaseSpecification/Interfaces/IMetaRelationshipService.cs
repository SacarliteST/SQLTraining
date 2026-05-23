using SqlTraining.Application.Common;
using SqlTraining.Application.Common.Exceptions;
using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.DataBaseSpecification.Interfaces;

/// <summary>
/// Описывает контракт сервиса для управления связями (внешними ключами) между мета-атрибутами.
/// </summary>
public interface IMetaRelationshipService : IBaseCrudService<MetaRelationship, MetaRelationshipDto, MetaRelationshipId>
{
    /// <summary>
    /// Регистрирует новую связь (Foreign Key) между двумя колонками.
    /// </summary>
    /// <param name="command">Данные о связи (исходная колонка, целевая колонка, правила каскадного обновления/удаления).</param>
    /// <param name="ct">Токен для отмены асинхронной операции.</param>
    /// <returns>DTO созданной связи.</returns>
    Task<MetaRelationshipDto> CreateAsync(CreateMetaRelationshipCommand command, CancellationToken ct = default);

    /// <summary>
    /// Обновляет параметры существующей связи (название или правила каскадности).
    /// </summary>
    /// <param name="command">Команда с новыми параметрами связи.</param>
    /// <param name="ct">Токен для отмены асинхронной операции.</param>
    /// <exception cref="EntityNotFoundException">
    /// Выбрасывается, если запрашиваемая связь не найдена.
    /// </exception>
    Task UpdateAsync(UpdateMetaRelationshipCommand command, CancellationToken ct = default);
}
