using SqlTraining.Application.Common;
using SqlTraining.Application.Features.Tasks.Commands;
using SqlTraining.Application.Features.Tasks.DTOs;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.Tasks.Interface;

/// <summary>
/// Интерфейс сервиса управления темами.
/// </summary>
public interface ITopicService : IBaseCrudService<Topic, TopicDto, TopicId>
{
    /// <summary>
    /// Создает новую тему.
    /// </summary>
    /// <param name="command">Команда с данными для создания темы.</param>
    /// <param name="ct">Токен отмены асинхронной операции.</param>
    /// <returns>DTO созданной темы.</returns>
    Task<TopicDto> CreateAsync(CreateTopicCommand command, CancellationToken ct = default);

    /// <summary>
    /// Обновляет название темы.
    /// </summary>
    /// <param name="command">Команда с обновленными данными темы.</param>
    /// <param name="ct">Токен отмены асинхронной операции.</param>
    Task UpdateAsync(UpdateTopicCommand command, CancellationToken ct = default);
}
