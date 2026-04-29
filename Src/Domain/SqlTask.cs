using SqlTraining.Domain.Common;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Domain;

/// <summary>
/// Задание интеллектуального тренажера.
/// </summary>
public sealed class SqlTask : AuditableEntity<SqlTaskId, IdentityUserId>
{
    /// <summary>
    /// Идентификатор целевой базы данных.
    /// </summary>
    public TargetDbId TargetDbId { get; private set; }

    /// <summary>
    /// Идентификатор темы.
    /// </summary>
    public TopicId TopicId { get; private set; }

    /// <summary>
    /// Идентификатор эталонного запроса.
    /// </summary>
    public SqlQueryId SqlQueryId { get; private set; }

    /// <summary>
    /// Наименование задания.
    /// </summary>
    public string TaskName { get; private set; }

    /// <summary>
    /// Текст (условие) задания.
    /// </summary>
    public string TaskText { get; private set; }

    /// <summary>
    /// Уровень сложности.
    /// </summary>
    public short DifficultyLevel { get; private set; }

    /// <summary>
    /// Целевая база данных (песочница).
    /// </summary>
    public TargetDb TargetDb { get; private set; } = null!;

    /// <summary>
    /// Тема задания.
    /// </summary>
    public Topic Topic { get; private set; } = null!;

    /// <summary>
    /// Эталонный запрос.
    /// </summary>
    public SqlQuery SqlQuery { get; private set; } = null!;

    private SqlTask(
        SqlTaskId id,
        TargetDbId targetDbId,
        TopicId topicId,
        SqlQueryId sqlQueryId,
        string taskName,
        string taskText,
        short difficultyLevel) : base(id)
    {
        TargetDbId = targetDbId;
        TopicId = topicId;
        SqlQueryId = sqlQueryId;
        TaskName = taskName;
        TaskText = taskText;
        DifficultyLevel = difficultyLevel;
    }

    /// <summary>
    /// Создает новое задание тренажера.
    /// </summary>
    /// <param name="id">Идентификатор (если null, будет сгенерирован новый).</param>
    /// <param name="targetDbId">ID целевой БД.</param>
    /// <param name="topicId">ID темы.</param>
    /// <param name="sqlQueryId">ID эталонного запроса.</param>
    /// <param name="taskName">Имя задания.</param>
    /// <param name="taskText">Текст задания.</param>
    /// <param name="difficultyLevel">Сложность.</param>
    /// <param name="creatorId">Идентификатор автора создания.</param>
    /// <returns>Экземпляр задания.</returns>
    public static SqlTask Create(
        SqlTaskId? id,
        TargetDbId targetDbId,
        TopicId topicId,
        SqlQueryId sqlQueryId,
        string taskName,
        string taskText,
        short difficultyLevel,
        IdentityUserId creatorId)
    {
        var task = new SqlTask(
            id ?? SqlTaskId.New(),
            targetDbId,
            topicId,
            sqlQueryId,
            taskName,
            taskText,
            difficultyLevel);

        task.SetCreated(creatorId, DateTimeOffset.UtcNow);
        return task;
    }

    /// <summary>
    /// Обновляет основные данные задания.
    /// </summary>
    /// <param name="taskName">Новое имя.</param>
    /// <param name="taskText">Новое условие.</param>
    /// <param name="difficultyLevel">Новая сложность.</param>
    /// <param name="updaterId">Идентификатор автора изменений.</param>
    public void Update(string taskName, string taskText, short difficultyLevel, IdentityUserId updaterId) // Исправлено: UserId -> IdentityUserId
    {
        TaskName = taskName;
        TaskText = taskText;
        DifficultyLevel = difficultyLevel;
        SetUpdated(updaterId, DateTimeOffset.UtcNow);
    }
}
