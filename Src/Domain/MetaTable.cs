using SqlTraining.Domain.Common;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Domain;

/// <summary>
/// Описание структуры мета-таблицы в целевой песочнице.
/// </summary>
public sealed class MetaTable : AuditableEntity<MetaTableId, IdentityUserId>
{
    /// <summary>
    /// Идентификатор целевой базы данных (песочницы).
    /// </summary>
    public TargetDbId TargetDbId { get; private set; }

    /// <summary>
    /// Системное имя таблицы в базе данных.
    /// </summary>
    public string TableName { get; private set; }

    /// <summary>
    /// Пользовательское описание таблицы.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Навигационное свойство целевой базы данных.
    /// </summary>
    public TargetDb TargetDb { get; private set; } = default!;

    private readonly List<MetaAttribute> attributes = [];

    /// <summary>
    /// Коллекция мета-атрибутов (колонок) данной таблицы.
    /// </summary>
    public IReadOnlyCollection<MetaAttribute> Attributes => attributes.AsReadOnly();

    private readonly List<DataRecord> dataRecords = [];

    /// <summary>
    /// Коллекция строк данных (EAV-якорей), принадлежащих таблице.
    /// </summary>
    public IReadOnlyCollection<DataRecord> DataRecords => dataRecords.AsReadOnly();

    private MetaTable(MetaTableId id, TargetDbId targetDbId, string tableName, string? description) : base(id)
    {
        TargetDbId = targetDbId;
        TableName = tableName;
        Description = description;
    }

    /// <summary>
    /// Создает описание новой таблицы.
    /// </summary>
    public static MetaTable Create(
        MetaTableId? id,
        TargetDbId targetDbId,
        string tableName,
        string? description,
        IdentityUserId creatorId)
    {
        var metaTable = new MetaTable(
            id ?? MetaTableId.New(),
            targetDbId,
            tableName,
            description);

        metaTable.SetCreated(creatorId, DateTimeOffset.UtcNow);
        return metaTable;
    }

    /// <summary>
    /// Обновляет параметры мета-таблицы.
    /// </summary>
    public void Update(string tableName, string? description, IdentityUserId updaterId)
    {
        TableName = tableName;
        Description = description;

        SetUpdated(updaterId, DateTimeOffset.UtcNow);
    }
}
