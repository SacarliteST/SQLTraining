namespace SqlTraining.Contracts.ParameterDefinition;

/// <summary>
/// Модель запроса на создание нового определения параметра.
/// </summary>
public sealed class CreateParameterDefinitionRequest
{
    /// <summary>
    /// Строковый идентификатор физического типа данных, к которому относится параметр.
    /// </summary>
    public string PhysicalTypeId { get; set; } = string.Empty;

    /// <summary>
    /// Уникальный системный ключ параметра.
    /// </summary>
    public string ParameterKey { get; set; } = string.Empty;

    /// <summary>
    /// Отображаемое имя параметра для интерфейса.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Тип ввода (например, text, number, select).
    /// </summary>
    public string InputType { get; set; } = string.Empty;

    /// <summary>
    /// Значение параметра по умолчанию.
    /// </summary>
    public string? DefaultValue { get; set; }

    /// <summary>
    /// Порядок сортировки параметра при отображении.
    /// </summary>
    public short SortOrder { get; set; }

    /// <summary>
    /// SQL-фрагмент, который будет сгенерирован для этого параметра.
    /// </summary>
    public string SqlFragment { get; set; } = string.Empty;

    /// <summary>
    /// Флаг обязательности заполнения параметра.
    /// </summary>
    public bool IsRequired { get; set; }

    /// <summary>
    /// Префикс, добавляемый к значению при генерации SQL.
    /// </summary>
    public string? ValuePrefix { get; set; }

    /// <summary>
    /// Суффикс, добавляемый к значению при генерации SQL.
    /// </summary>
    public string? ValueSuffix { get; set; }

    /// <summary>
    /// Разделитель, если параметр поддерживает множественные значения.
    /// </summary>
    public string? Separator { get; set; }
}
