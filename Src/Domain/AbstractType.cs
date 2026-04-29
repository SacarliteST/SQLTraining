using SqlTraining.Domain.Common;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Domain;

/// <summary>
/// Абстрактный тип данных, не зависящий от конкретной СУБД.
/// </summary>
public sealed class AbstractType : AuditableEntity<AbstractTypeId, IdentityUserId>
{
    /// <summary>
    /// Наименование абстрактного типа (например, "Строка", "Целое число").
    /// </summary>
    public string TypeName { get; private set; }

    /// <summary>
    /// Описание назначения абстрактного типа данных.
    /// </summary>
    public string? Description { get; private set; }

    private readonly List<TypeMapping> typeMappings = [];

    /// <summary>
    /// Маппинги данного абстрактного типа на физические типы в разных СУБД.
    /// </summary>
    public IReadOnlyCollection<TypeMapping> TypeMappings => typeMappings.AsReadOnly();

    private AbstractType(AbstractTypeId id, string typeName, string? description) : base(id)
    {
        TypeName = typeName;
        Description = description;
    }

    /// <summary>
    /// Создает новый абстрактный тип данных.
    /// </summary>
    public static AbstractType Create(
        AbstractTypeId? id,
        string typeName,
        string? description,
        IdentityUserId creatorId)
    {
        var abstractType = new AbstractType(id ?? AbstractTypeId.New(), typeName, description);
        abstractType.SetCreated(creatorId, DateTimeOffset.UtcNow);
        return abstractType;
    }

    /// <summary>
    /// Обновляет описание или имя абстрактного типа.
    /// </summary>
    public void Update(string typeName, string? description, IdentityUserId updaterId)
    {
        TypeName = typeName;
        Description = description;
        SetUpdated(updaterId, DateTimeOffset.UtcNow);
    }
}
