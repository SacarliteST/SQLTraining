namespace SqlPenitrator.Domain;

/// <summary>
/// Задание интеллектуального тренажера
/// </summary>
public sealed class SqlTask
{
    public Guid Id { get; private set; }
    public Guid TargetDbId { get; private set; }
    public Guid TopicId { get; private set; }
    public Guid ReferenceQueryId { get; private set; }
    public string TaskName { get; private set; } = String.Empty;
    public string TaskText { get; private set; } = String.Empty;
    public short DifficultyLevel { get; private set; }

    // Navigation properties
    public TargetDb TargetDb { get; private set; } = null!;
    public Topic Topic { get; private set; } = null!;
    public ReferenceQuery ReferenceQuery { get; private set; } = null!;

    private SqlTask(
        Guid? id,
        Guid targetDbId,
        Guid topicId,
        Guid referenceQueryId,
        string taskName,
        string taskText,
        short difficultyLevel)
    {
        Id = id ?? Guid.NewGuid();
        TargetDbId = targetDbId;
        TopicId = topicId;
        ReferenceQueryId = referenceQueryId;
        TaskName = taskName;
        TaskText = taskText;
        DifficultyLevel = difficultyLevel;
    }

    /// <summary>
    /// Создать новое задание
    /// </summary>
    public static SqlTask Create(
        Guid? id,
        Guid targetDbId,
        Guid topicId,
        Guid referenceQueryId,
        string taskName,
        string taskText,
        short difficultyLevel)
    {
        return new SqlTask(
            id,
            targetDbId,
            topicId,
            referenceQueryId,
            taskName,
            taskText,
            difficultyLevel);
    }

    /// <summary>
    /// Обновить основные данные задания
    /// </summary>
    public void Update(string taskName, string taskText, short difficultyLevel)
    {
        TaskName = taskName;
        TaskText = taskText;
        DifficultyLevel = difficultyLevel;
    }

    /// <summary>
    /// Изменить привязку к базе данных и теме
    /// </summary>
    public void Relocate(Guid targetDbId, Guid topicId)
    {
        TargetDbId = targetDbId;
        TopicId = topicId;
    }
}
