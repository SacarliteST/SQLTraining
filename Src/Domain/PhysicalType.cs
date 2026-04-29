using SqlTraining.Domain.Common;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Domain;

/// <summary>
/// Физический тип данных, специфичный для конкретной СУБД.
/// </summary>
public sealed class PhysicalType : AuditableEntity<PhysicalTypeId, IdentityUserId>
{
    /// <summary>
    /// Идентификатор СУБД из справочника.
    /// </summary>
    public DbmsDictionaryId DbmsId { get; private set; }

    /// <summary>
    /// Наименование типа в СУБД (например, VARCHAR, INT).
    /// </summary>
    public string TypeName { get; private set; }

    /// <summary>
    /// Навигационное свойство для связи со справочником СУБД.
    /// </summary>
    public DbmsDictionary Dbms { get; private set; } = default!;

    private readonly List<ParameterDefinition> parameterDefinitions = [];

    /// <summary>
    /// Определения параметров, применяемых к данному физическому типу.
    /// </summary>
    public IReadOnlyCollection<ParameterDefinition> ParameterDefinitions => parameterDefinitions.AsReadOnly();

    private PhysicalType(PhysicalTypeId id, DbmsDictionaryId dbmsId, string typeName) : base(id)
    {
        DbmsId = dbmsId;
        TypeName = typeName;
    }

    /// <summary>
    /// Создает новый физический тип данных.
    /// </summary>
    /// <param name="id">Идентификатор (если null, будет сгенерирован новый).</param>
    /// <param name="dbmsId">Идентификатор целевой СУБД.</param>
    /// <param name="typeName">Название физического типа.</param>
    /// <param name="creatorId">Идентификатор пользователя-создателя.</param>
    /// <returns>Экземпляр физического типа.</returns>
    public static PhysicalType Create(
        PhysicalTypeId? id,
        DbmsDictionaryId dbmsId,
        string typeName,
        IdentityUserId creatorId)
    {
        var physicalType = new PhysicalType(id ?? PhysicalTypeId.New(), dbmsId, typeName);

        physicalType.SetCreated(creatorId, DateTimeOffset.UtcNow);
        return physicalType;
    }

    /// <summary>
    /// Обновляет наименование физического типа.
    /// </summary>
    /// <param name="typeName">Новое наименование типа.</param>
    /// <param name="updaterId">Идентификатор пользователя, обновляющего запись.</param>
    public void Update(string typeName, IdentityUserId updaterId)
    {
        TypeName = typeName;
        SetUpdated(updaterId, DateTimeOffset.UtcNow);
    }
}
