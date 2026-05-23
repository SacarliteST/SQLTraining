using SqlTraining.Domain.Common;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Domain;

/// <summary>
/// Значение параметра, примененное к конкретному мета-атрибуту (колонке).
/// </summary>
public sealed class AttributeParameterValue : AuditableEntity<AttributeParameterValueId, IdentityUserId>
{
    /// <summary>
    /// Идентификатор мета-атрибута (колонки).
    /// </summary>
    public MetaAttributeId MetaAttributeId { get; private set; }

    /// <summary>
    /// Идентификатор определения параметра физического типа.
    /// </summary>
    public ParameterDefinitionId ParameterDefinitionId { get; private set; }

    /// <summary>
    /// Установленное значение параметра.
    /// </summary>
    public string ParameterValue { get; private set; }

    /// <summary>
    /// Навигационное свойство мета-атрибута.
    /// </summary>
    public MetaAttribute MetaAttribute { get; private set; } = default!;

    /// <summary>
    /// Навигационное свойство определения параметра.
    /// </summary>
    public ParameterDefinition ParameterDefinition { get; private set; } = default!;

    private AttributeParameterValue(
        AttributeParameterValueId id,
        MetaAttributeId metaAttributeId,
        ParameterDefinitionId parameterDefinitionId,
        string parameterValue) : base(id)
    {
        MetaAttributeId = metaAttributeId;
        ParameterDefinitionId = parameterDefinitionId;
        ParameterValue = parameterValue;
    }

    /// <summary>
    /// Создает новое значение параметра для атрибута.
    /// </summary>
    public static AttributeParameterValue Create(
        AttributeParameterValueId? id,
        MetaAttributeId metaAttributeId,
        ParameterDefinitionId parameterDefinitionId,
        string parameterValue,
        IdentityUserId creatorId)
    {
        var value = new AttributeParameterValue(
            id ?? AttributeParameterValueId.New(),
            metaAttributeId,
            parameterDefinitionId,
            parameterValue);

        value.SetCreated(creatorId, DateTimeOffset.UtcNow);
        return value;
    }

    /// <summary>
    /// Обновляет значение параметра.
    /// </summary>
    public void Update(string parameterValue, IdentityUserId updaterId)
    {
        ParameterValue = parameterValue;
        SetUpdated(updaterId, DateTimeOffset.UtcNow);
    }
}
