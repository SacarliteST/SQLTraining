namespace SqlTraining.Contracts.ParameterDefinition;

/// <summary>
/// Модель ответа с информацией об определении параметра.
/// </summary>
public class ParameterDefinitionResponse
{
    /// <summary>
    /// Уникальный строковый идентификатор определения параметра.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор физического типа данных.
    /// </summary>
    public string PhysicalTypeId { get; set; } = string.Empty;

    /// <summary>
    /// Уникальный системный ключ параметра.
    /// </summary>
    public string ParameterKey { get; set; } = string.Empty;

    /// <summary>
    /// Отображаемое имя параметра.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Тип ввода.
    /// </summary>
    public string InputType { get; set; } = string.Empty;

    /// <summary>
    /// Значение по умолчанию.
    /// </summary>
    public string? DefaultValue { get; set; }

    /// <summary>
    /// Порядок сортировки.
    /// </summary>
    public short SortOrder { get; set; }

    /// <summary>
    /// Сгенерированный SQL-фрагмент.
    /// </summary>
    public string SqlFragment { get; set; } = string.Empty;

    /// <summary>
    /// Обязательность параметра.
    /// </summary>
    public bool IsRequired { get; set; }

    /// <summary>
    /// Префикс значения.
    /// </summary>
    public string? ValuePrefix { get; set; }

    /// <summary>
    /// Суффикс значения.
    /// </summary>
    public string? ValueSuffix { get; set; }

    /// <summary>
    /// Разделитель для множественных значений.
    /// </summary>
    public string? Separator { get; set; }
}
