namespace SqlPenitrator.Domain;

public sealed class Topic
{
    public Guid Id { get; private set; }
    public string TopicName { get; private set; } = string.Empty;
    public Guid? ParentTopicId { get; private set; }

    public Topic? ParentTopic { get; private set; }

    private readonly List<Topic> subTopics = [];
    public IReadOnlyCollection<Topic> SubTopics => subTopics.AsReadOnly();

    private readonly List<SqlTask> tasks = [];
    public IReadOnlyCollection<SqlTask> Tasks => tasks.AsReadOnly();

    private Topic(Guid? id, string topicName, Guid? parentTopicId)
    {
        Id = id ?? Guid.NewGuid();
        TopicName = topicName;
        ParentTopicId = parentTopicId;
    }

    public static Topic Create(Guid? id, string topicName, Guid? parentTopicId)
        => new(id, topicName, parentTopicId);

    public void Update(string topicName)
    {
        TopicName = topicName;
    }
}
