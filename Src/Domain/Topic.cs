using SqlTraining.Domain.Common;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Domain;

/// <summary>
/// Тематический раздел (тема) для группировки заданий интеллектуального тренажера.
/// </summary>
public sealed class Topic : AuditableEntity<TopicId, IdentityUserId>
{
    /// <summary>
    /// Название темы.
    /// </summary>
    public string TopicName { get; private set; }

    /// <summary>
    /// Идентификатор родительской темы (если тема вложенная).
    /// </summary>
    public TopicId? ParentTopicId { get; private set; }

    /// <summary>
    /// Навигационное свойство родительской темы.
    /// </summary>
    public Topic? ParentTopic { get; private set; }

    private readonly List<Topic> subTopics = [];

    /// <summary>
    /// Список дочерних тем (подтем).
    /// </summary>
    public IReadOnlyCollection<Topic> SubTopics => subTopics.AsReadOnly();

    private readonly List<SqlTask> tasks = [];

    /// <summary>
    /// Список заданий, привязанных к данной теме.
    /// </summary>
    public IReadOnlyCollection<SqlTask> Tasks => tasks.AsReadOnly();

    private Topic(TopicId id, string topicName, TopicId? parentTopicId) : base(id)
    {
        TopicName = topicName;
        ParentTopicId = parentTopicId;
    }

    /// <summary>
    /// Создает новую тему (раздел).
    /// </summary>
    /// <param name="id">Идентификатор темы (если null, генерируется новый).</param>
    /// <param name="topicName">Название темы.</param>
    /// <param name="parentTopicId">Идентификатор родительской темы (null для корневых).</param>
    /// <param name="creatorId">Идентификатор пользователя, создавшего тему.</param>
    /// <returns>Экземпляр темы.</returns>
    public static Topic Create(
        TopicId? id,
        string topicName,
        TopicId? parentTopicId,
        IdentityUserId creatorId)
    {
        var topic = new Topic(
            id ?? TopicId.New(),
            topicName,
            parentTopicId);

        topic.SetCreated(creatorId, DateTimeOffset.UtcNow);
        return topic;
    }

    /// <summary>
    /// Обновляет основную информацию о теме.
    /// </summary>
    /// <param name="topicName">Новое название темы.</param>
    /// <param name="updaterId">Идентификатор пользователя, вносящего изменения.</param>
    public void Update(string topicName, IdentityUserId updaterId)
    {
        TopicName = topicName;
        SetUpdated(updaterId, DateTimeOffset.UtcNow);
    }

    /// <summary>
    /// Перемещает тему в другой родительский узел.
    /// </summary>
    /// <param name="newParentTopicId">Идентификатор новой родительской темы.</param>
    /// <param name="updaterId">Идентификатор пользователя, вносящего изменения.</param>
    public void Move(TopicId? newParentTopicId, IdentityUserId updaterId)
    {
        ParentTopicId = newParentTopicId;
        SetUpdated(updaterId, DateTimeOffset.UtcNow);
    }
}
