namespace SqlTraining.Contracts.AttributeParameterValue;

/// <summary>
/// Модель ответа с информацией о значении параметра атрибута.
/// </summary>
public class AttributeParameterValueResponse
{
    /// <summary>
    /// Уникальный строковый идентификатор записи.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор мета-атрибута (колонки).
    /// </summary>
    public string MetaAttributeId { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор определения параметра физического типа.
    /// </summary>
    public string ParameterDefinitionId { get; set; } = string.Empty;

    /// <summary>
    /// Установленное значение параметра.
    /// </summary>
    public string ParameterValue { get; set; } = string.Empty;
}
