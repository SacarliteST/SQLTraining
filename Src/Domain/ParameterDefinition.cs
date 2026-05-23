using SqlTraining.Domain.Common;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Domain;

/// <summary>
/// Определение параметра конфигурации для физического типа данных СУБД.
/// </summary>
public sealed class ParameterDefinition : AuditableEntity<ParameterDefinitionId, IdentityUserId>
{
    /// <summary>
    /// Идентификатор физического типа данных, к которому относится параметр.
    /// </summary>
    public PhysicalTypeId PhysicalTypeId { get; private set; }

    /// <summary>
    /// Уникальный системный ключ параметра.
    /// </summary>
    public string ParameterKey { get; private set; }

    /// <summary>
    /// Отображаемое имя параметра для интерфейса.
    /// </summary>
    public string DisplayName { get; private set; }

    /// <summary>
    /// Тип ввода (например, text, number, select).
    /// </summary>
    public string InputType { get; private set; }

    /// <summary>
    /// Значение параметра по умолчанию.
    /// </summary>
    public string? DefaultValue { get; private set; }

    /// <summary>
    /// Порядок сортировки параметра при отображении.
    /// </summary>
    public short SortOrder { get; private set; }

    /// <summary>
    /// SQL-фрагмент, который будет сгенерирован для этого параметра.
    /// </summary>
    public string SqlFragment { get; private set; }

    /// <summary>
    /// Флаг обязательности заполнения параметра.
    /// </summary>
    public bool IsRequired { get; private set; }

    /// <summary>
    /// Префикс, добавляемый к значению при генерации SQL.
    /// </summary>
    public string? ValuePrefix { get; private set; }

    /// <summary>
    /// Суффикс, добавляемый к значению при генерации SQL.
    /// </summary>
    public string? ValueSuffix { get; private set; }

    /// <summary>
    /// Разделитель, если параметр поддерживает множественные значения.
    /// </summary>
    public string? Separator { get; private set; }

    /// <summary>
    /// Навигационное свойство физического типа данных.
    /// </summary>
    public PhysicalType PhysicalType { get; private set; } = default!;

    private readonly List<AttributeParameterValue> attributeParameterValues = [];

    /// <summary>
    /// Значения данного параметра, привязанные к конкретным атрибутам.
    /// </summary>
    public IReadOnlyCollection<AttributeParameterValue> AttributeParameterValues => attributeParameterValues.AsReadOnly();

    private ParameterDefinition(
        ParameterDefinitionId id,
        PhysicalTypeId physicalTypeId,
        string parameterKey,
        string displayName,
        string inputType,
        string? defaultValue,
        short sortOrder,
        string sqlFragment,
        bool isRequired,
        string? valuePrefix,
        string? valueSuffix,
        string? separator) : base(id)
    {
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

    /// <summary>
    /// Создает новое определение параметра.
    /// </summary>
    public static ParameterDefinition Create(
        ParameterDefinitionId? id,
        PhysicalTypeId physicalTypeId,
        string parameterKey,
        string displayName,
        string inputType,
        string? defaultValue,
        short sortOrder,
        string sqlFragment,
        bool isRequired,
        string? valuePrefix,
        string? valueSuffix,
        string? separator,
        IdentityUserId creatorId)
    {
        var paramDef = new ParameterDefinition(
            id ?? ParameterDefinitionId.New(),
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

        paramDef.SetCreated(creatorId, DateTimeOffset.UtcNow);
        return paramDef;
    }

    /// <summary>
    /// Обновляет атрибуты параметра.
    /// </summary>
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
        string? separator,
        IdentityUserId updaterId)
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

        SetUpdated(updaterId, DateTimeOffset.UtcNow);
    }
}
