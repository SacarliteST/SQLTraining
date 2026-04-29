namespace SqlTraining.Contracts.Topic;

/// <summary>
/// Модель запроса на создание нового тематического раздела (темы).
/// </summary>
public sealed class CreateTopicRequest
{
    /// <summary>
    /// Название темы (например, 'Агрегатные функции').
    /// </summary>
    public string TopicName { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор родительской темы для создания вложенной структуры.
    /// Передайте null для создания темы верхнего уровня.
    /// </summary>
    public string? ParentTopicId { get; set; }
}
