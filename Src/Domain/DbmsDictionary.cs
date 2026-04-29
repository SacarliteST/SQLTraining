using SqlTraining.Domain.Common;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Domain;

/// <summary>
/// Справочник поддерживаемых Систем Управления Базами Данных (СУБД).
/// </summary>
public sealed class DbmsDictionary : AuditableEntity<DbmsDictionaryId, IdentityUserId>
{
    /// <summary>
    /// Человекочитаемое наименование СУБД (например, "PostgreSQL 14").
    /// </summary>
    public string DbmsName { get; private set; }

    /// <summary>
    /// Системное наименование СУБД для внутренней логики (например, "postgresql").
    /// </summary>
    public string DbmsSystemName { get; private set; }

    private readonly List<PhysicalType> physicalTypes = [];

    /// <summary>
    /// Физические типы данных, доступные в данной СУБД.
    /// </summary>
    public IReadOnlyCollection<PhysicalType> PhysicalTypes => physicalTypes.AsReadOnly();

    private readonly List<TypeMapping> typeMappings = [];

    /// <summary>
    /// Маппинги абстрактных типов на физические для данной СУБД.
    /// </summary>
    public IReadOnlyCollection<TypeMapping> TypeMappings => typeMappings.AsReadOnly();

    private DbmsDictionary(DbmsDictionaryId id, string dbmsName, string dbmsSystemName) : base(id)
    {
        DbmsName = dbmsName;
        DbmsSystemName = dbmsSystemName;
    }

    /// <summary>
    /// Создает новую запись в справочнике СУБД.
    /// </summary>
    public static DbmsDictionary Create(
        DbmsDictionaryId? id,
        string dbmsName,
        string dbmsSystemName,
        IdentityUserId creatorId)
    {
        var dbms = new DbmsDictionary(id ?? DbmsDictionaryId.New(), dbmsName, dbmsSystemName);
        dbms.SetCreated(creatorId, DateTimeOffset.UtcNow);
        return dbms;
    }

    /// <summary>
    /// Обновляет данные СУБД.
    /// </summary>
    public void Update(string dbmsName, string dbmsSystemName, IdentityUserId updaterId)
    {
        DbmsName = dbmsName;
        DbmsSystemName = dbmsSystemName;
        SetUpdated(updaterId, DateTimeOffset.UtcNow);
    }
}
