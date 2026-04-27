namespace SqlPenitrator.Domain;

public sealed class AttributeParameterValue
{
    public Guid Id { get; private set; }
    public Guid MetaAttributeId { get; private set; }
    public Guid ParameterDefinitionId { get; private set; }
    public string ParameterValue { get; private set; } = string.Empty;

    public MetaAttribute MetaAttribute { get; private set; } = null!;
    public ParameterDefinition ParameterDefinition { get; private set; } = null!;

    private AttributeParameterValue(Guid? id, Guid metaAttributeId, Guid parameterDefinitionId, string parameterValue)
    {
        Id = id ?? Guid.NewGuid();
        MetaAttributeId = metaAttributeId;
        ParameterDefinitionId = parameterDefinitionId;
        ParameterValue = parameterValue;
    }

    public static AttributeParameterValue Create(Guid? id, Guid metaAttributeId, Guid parameterDefinitionId, string parameterValue)
        => new(id, metaAttributeId, parameterDefinitionId, parameterValue);

    /// <summary>
    /// Обновить значение параметра
    /// </summary>
    public void Update(string parameterValue)
    {
        ParameterValue = parameterValue;
    }
}
