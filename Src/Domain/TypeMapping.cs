using SqlTraining.Domain.Common;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Domain;

/// <summary>
/// Маппинг (сопоставление) между абстрактным типом данных и физическим типом в конкретной СУБД.
/// </summary>
public sealed class TypeMapping : AuditableEntity<TypeMappingId, IdentityUserId>
{
    /// <summary>
    /// Идентификатор абстрактного типа.
    /// </summary>
    public AbstractTypeId AbstractTypeId { get; private set; }

    /// <summary>
    /// Идентификатор физического типа в целевой СУБД.
    /// </summary>
    public PhysicalTypeId PhysicalTypeId { get; private set; }

    /// <summary>
    /// Идентификатор словаря СУБД.
    /// </summary>
    public DbmsDictionaryId DbmsId { get; private set; }

    /// <summary>
    /// Признак того, что данный маппинг используется по умолчанию для указанного абстрактного типа в этой СУБД.
    /// </summary>
    public bool IsDefault { get; private set; }

    /// <summary>
    /// Навигационное свойство абстрактного типа.
    /// </summary>
    public AbstractType AbstractType { get; private set; } = default!;

    /// <summary>
    /// Навигационное свойство физического типа.
    /// </summary>
    public PhysicalType PhysicalType { get; private set; } = default!;

    /// <summary>
    /// Навигационное свойство справочника СУБД.
    /// </summary>
    public DbmsDictionary Dbms { get; private set; } = default!;

    private TypeMapping(
        TypeMappingId id,
        AbstractTypeId abstractTypeId,
        PhysicalTypeId physicalTypeId,
        DbmsDictionaryId dbmsId,
        bool isDefault) : base(id)
    {
        AbstractTypeId = abstractTypeId;
        PhysicalTypeId = physicalTypeId;
        DbmsId = dbmsId;
        IsDefault = isDefault;
    }

    /// <summary>
    /// Создает новый маппинг типов.
    /// </summary>
    /// <param name="id">Идентификатор маппинга (если null, будет сгенерирован новый).</param>
    /// <param name="abstractTypeId">Идентификатор абстрактного типа.</param>
    /// <param name="physicalTypeId">Идентификатор физического типа.</param>
    /// <param name="dbmsId">Идентификатор СУБД.</param>
    /// <param name="isDefault">Флаг использования по умолчанию.</param>
    /// <param name="creatorId">Идентификатор пользователя, создавшего маппинг.</param>
    /// <returns>Экземпляр маппинга типов.</returns>
    public static TypeMapping Create(
        TypeMappingId? id,
        AbstractTypeId abstractTypeId,
        PhysicalTypeId physicalTypeId,
        DbmsDictionaryId dbmsId,
        bool isDefault,
        IdentityUserId creatorId)
    {
        var mapping = new TypeMapping(
            id ?? TypeMappingId.New(),
            abstractTypeId,
            physicalTypeId,
            dbmsId,
            isDefault);

        mapping.SetCreated(creatorId, DateTimeOffset.UtcNow);
        return mapping;
    }

    /// <summary>
    /// Обновляет признак использования маппинга по умолчанию.
    /// </summary>
    /// <param name="isDefault">Новое значение флага по умолчанию.</param>
    /// <param name="updaterId">Идентификатор пользователя, обновляющего запись.</param>
    public void Update(bool isDefault, IdentityUserId updaterId)
    {
        IsDefault = isDefault;
        SetUpdated(updaterId, DateTimeOffset.UtcNow);
    }
}
