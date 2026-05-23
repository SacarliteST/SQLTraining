namespace SqlTraining.Contracts.Topic;

/// <summary>
/// Модель запроса на изменение названия существующей темы.
/// </summary>
public sealed class UpdateTopicRequest
{
    /// <summary>
    /// Новое название темы.
    /// </summary>
    public string TopicName { get; set; } = string.Empty;
}
