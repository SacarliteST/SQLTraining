using SqlTraining.Application.Common;
using SqlTraining.Application.Common.Exceptions;
using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.DataBaseSpecification.Interfaces;

/// <summary>
/// Описывает контракт сервиса для управления мета-колонками (атрибутами) внутри таблиц.
/// </summary>
public interface IMetaAttributeService : IBaseCrudService<MetaAttribute, MetaAttributeDto, MetaAttributeId>
{
    /// <summary>
    /// Добавляет новый атрибут (колонку) в указанную мета-таблицу.
    /// </summary>
    /// <param name="command">Объект команды с конфигурацией колонки (имя, тип данных, ключи, обязательность).</param>
    /// <param name="ct">Токен для отмены асинхронной операции.</param>
    /// <returns>DTO созданного атрибута.</returns>
    Task<MetaAttributeDto> CreateAsync(CreateMetaAttributeCommand command, CancellationToken ct = default);

    /// <summary>
    /// Изменяет настройки существующего атрибута (переименование, изменение ключей или порядка сортировки).
    /// </summary>
    /// <param name="command">Объект команды с обновленными настройками атрибута.</param>
    /// <param name="ct">Токен для отмены асинхронной операции.</param>
    /// <exception cref="EntityNotFoundException">
    /// Выбрасывается, если атрибут с указанным ID отсутствует.
    /// </exception>
    Task UpdateAsync(UpdateMetaAttributeCommand command, CancellationToken ct = default);
}
