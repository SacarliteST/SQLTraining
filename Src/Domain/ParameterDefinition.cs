namespace SqlPenitrator.Domain;

public sealed class ParameterDefinition
{
    public Guid Id { get; private set; }
    public Guid PhysicalTypeId { get; private set; }
    public string ParameterKey { get; private set; } = String.Empty;
    public string DisplayName { get; private set; } = String.Empty;
    public string InputType { get; private set; } = String.Empty;
    public string? DefaultValue { get; private set; }
    public short SortOrder { get; private set; }
    public string SqlFragment { get; private set; } = String.Empty;
    public bool IsRequired { get; private set; }
    public string? ValuePrefix { get; private set; }
    public string? ValueSuffix { get; private set; }
    public string? Separator { get; private set; }

    // Navigation properties
    public PhysicalType PhysicalType { get; private set; } = null!;

    private readonly List<AttributeParameterValue> attributeParameterValues = [];
    public IReadOnlyCollection<AttributeParameterValue> AttributeParameterValues => attributeParameterValues.AsReadOnly();

    private ParameterDefinition(
        Guid? id,
        Guid physicalTypeId,
        string parameterKey,
        string displayName,
        string inputType,
        string? defaultValue,
        short sortOrder,
        string sqlFragment,
        bool isRequired,
        string? valuePrefix,
        string? valueSuffix,
        string? separator)
    {
        Id = id ?? Guid.NewGuid();
        PhysicalTypeId = physicalTypeId;
        ParameterKey = parameterKey;
        DisplayName = displayName;
        InputType = inputType;
        DefaultValue = defaultValue;
        SortOrder = sortOrder;
        SqlFragment = sqlFragment;
        IsRequired = isRequired;
        ValuePrefix = valuePrefix;
        ValueSuffix = valueSuffix;
        Separator = separator;
    }

    public static ParameterDefinition Create(
        Guid? id,
        Guid physicalTypeId,
        string parameterKey,
        string displayName,
        string inputType,
        string? defaultValue,
        short sortOrder,
        string sqlFragment,
        bool isRequired,
        string? valuePrefix,
        string? valueSuffix,
        string? separator)
    {
        return new(
            id,
            physicalTypeId,
            parameterKey,
            displayName,
            inputType,
            defaultValue,
            sortOrder,
            sqlFragment,
            isRequired,
            valuePrefix,
            valueSuffix,
            separator);
    }

    public void Update(
        string parameterKey,
        string displayName,
        string inputType,
        string? defaultValue,
        short sortOrder,
        string sqlFragment,
        bool isRequired,
        string? valuePrefix,
        string? valueSuffix,
        string? separator)
    {
        ParameterKey = parameterKey;
        DisplayName = displayName;
        InputType = inputType;
        DefaultValue = defaultValue;
        SortOrder = sortOrder;
        SqlFragment = sqlFragment;
        IsRequired = isRequired;
        ValuePrefix = valuePrefix;
        ValueSuffix = valueSuffix;
        Separator = separator;
    }
}
