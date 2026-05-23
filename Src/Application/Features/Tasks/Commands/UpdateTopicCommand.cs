namespace SqlTraining.Application.Features.Tasks.Commands;

/// <summary>
/// Команда на изменение названия существующей темы.
/// </summary>
/// <param name="Id">Идентификатор обновляемой темы.</param>
/// <param name="TopicName">Новое название темы.</param>
public sealed record UpdateTopicCommand(string Id, string TopicName);
