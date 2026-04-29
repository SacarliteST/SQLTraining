namespace SqlTraining.Application.Features.Tasks.Commands;

/// <summary>
/// Команда на создание нового тематического раздела.
/// </summary>
/// <param name="TopicName">Название темы. Обязательное поле.</param>
/// <param name="ParentTopicId">ID родителя для создания вложенной структуры. Передайте null для верхнего уровня.</param>
public sealed record CreateTopicCommand(string TopicName, string? ParentTopicId);
