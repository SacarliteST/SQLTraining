namespace SqlTraining.Application.Features.Tasks.DTOs;

/// <summary>
/// Объект передачи данных для тематического раздела.
/// </summary>
/// <param name="Id">Уникальный идентификатор темы в формате Base64Url с префиксом 'sql-topic'.</param>
/// <param name="TopicName">Отображаемое название темы (например, 'Агрегатные функции').</param>
/// <param name="ParentTopicId">Идентификатор родительской темы. Равен null, если тема является корневой.</param>
public sealed record TopicDto(string Id, string TopicName, string? ParentTopicId);
