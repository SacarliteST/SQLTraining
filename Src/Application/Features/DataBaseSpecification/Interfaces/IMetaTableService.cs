using SqlTraining.Application.Common;
using SqlTraining.Application.Common.Exceptions;
using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.DataBaseSpecification.Interfaces;

/// <summary>
/// Описывает контракт сервиса для управления мета-описаниями таблиц базы данных.
/// Наследует базовые операции (чтение, удаление) из <see cref="IBaseCrudService{TEntity, TDto, TKey}"/>.
/// </summary>
public interface IMetaTableService : IBaseCrudService<MetaTable, MetaTableDto, MetaTableId>
{
    /// <summary>
    /// Создает описание новой мета-таблицы в целевой песочнице.
    /// </summary>
    /// <param name="command">Объект команды, содержащий данные для создания (ID песочницы, имя таблицы, описание).</param>
    /// <param name="ct">Токен для отмены асинхронной операции.</param>
    /// <returns>DTO созданной таблицы с присвоенным строковым идентификатором.</returns>
    Task<MetaTableDto> CreateAsync(CreateMetaTableCommand command, CancellationToken ct = default);

    /// <summary>
    /// Обновляет параметры существующей мета-таблицы (имя или описание).
    /// </summary>
    /// <param name="command">Объект команды с новыми данными и ID обновляемой записи.</param>
    /// <param name="ct">Токен для отмены асинхронной операции.</param>
    /// <exception cref="EntityNotFoundException">
    /// Выбрасывается, если таблица с указанным ID не найдена в базе данных.
    /// </exception>
    Task UpdateAsync(UpdateMetaTableCommand command, CancellationToken ct = default);
}
