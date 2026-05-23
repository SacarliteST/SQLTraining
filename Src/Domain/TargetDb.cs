using SqlTraining.Domain.Common;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Domain;

/// <summary>
/// Целевая песочница (БД), используемая для выполнения запросов.
/// </summary>
public sealed class TargetDb : AuditableEntity<TargetDbId, IdentityUserId>
{
    /// <summary>
    /// Идентификатор типа СУБД из справочника.
    /// </summary>
    public DbmsDictionaryId DbmsId { get; private set; }

    /// <summary>
    /// Наименование базы данных.
    /// </summary>
    public string DbName { get; private set; }

    /// <summary>
    /// Описание целевой базы данных.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Флаг, указывающий, доступна ли БД только для чтения.
    /// </summary>
    public bool IsReadOnly { get; private set; }

    /// <summary>
    /// Навигационное свойство для связи со справочником СУБД.
    /// </summary>
    public DbmsDictionary Dbms { get; private set; } = default!;

    private readonly List<MetaTable> metaTables = [];

    /// <summary>
    /// Коллекция мета-таблиц, принадлежащих данной базе данных.
    /// </summary>
    public IReadOnlyCollection<MetaTable> MetaTables => metaTables.AsReadOnly();

    private TargetDb(
        TargetDbId id,
        DbmsDictionaryId dbmsId,
        string dbName,
        string? description,
        bool isReadOnly) : base(id)
    {
        DbmsId = dbmsId;
        DbName = dbName;
        Description = description;
        IsReadOnly = isReadOnly;
    }

    /// <summary>
    /// Создает новую целевую базу данных (песочницу).
    /// </summary>
    /// <param name="id">Идентификатор (если null, генерируется новый).</param>
    /// <param name="dbmsId">Идентификатор СУБД.</param>
    /// <param name="dbName">Название базы данных.</param>
    /// <param name="description">Описание базы данных.</param>
    /// <param name="isReadOnly">Флаг "только чтение".</param>
    /// <param name="creatorId">Идентификатор пользователя, создающего запись.</param>
    /// <returns>Экземпляр целевой БД.</returns>
    public static TargetDb Create(
        TargetDbId? id,
        DbmsDictionaryId dbmsId,
        string dbName,
        string? description,
        bool isReadOnly,
        IdentityUserId creatorId)
    {
        var targetDb = new TargetDb(
            id ?? TargetDbId.New(),
            dbmsId,
            dbName,
            description,
            isReadOnly);

        targetDb.SetCreated(creatorId, DateTimeOffset.UtcNow);

        return targetDb;
    }

    /// <summary>
    /// Обновляет параметры целевой базы данных.
    /// </summary>
    /// <param name="dbName">Новое название базы данных.</param>
    /// <param name="description">Новое описание.</param>
    /// <param name="isReadOnly">Новый статус "только чтение".</param>
    /// <param name="updaterId">Идентификатор пользователя, обновляющего запись.</param>
    public void Update(
        string dbName,
        string? description,
        bool isReadOnly,
        IdentityUserId updaterId)
    {
        DbName = dbName;
        Description = description;
        IsReadOnly = isReadOnly;

        SetUpdated(updaterId, DateTimeOffset.UtcNow);
    }
}
