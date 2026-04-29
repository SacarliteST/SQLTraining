namespace SqlTraining.Contracts.Topic;

/// <summary>
/// Модель ответа с информацией о тематическом разделе.
/// </summary>
public class TopicResponse
{
    /// <summary>
    /// Уникальный строковый идентификатор темы.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Отображаемое название темы.
    /// </summary>
    public string TopicName { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор родительской темы (null, если корневая).
    /// </summary>
    public string? ParentTopicId { get; set; }
}
