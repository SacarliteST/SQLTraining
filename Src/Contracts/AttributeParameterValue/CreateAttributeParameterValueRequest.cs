namespace SqlTraining.Contracts.AttributeParameterValue;

/// <summary>
/// Модель запроса на создание нового значения параметра для атрибута.
/// </summary>
public sealed class CreateAttributeParameterValueRequest
{
    /// <summary>
    /// Строковый идентификатор целевого мета-атрибута (колонки).
    /// </summary>
    public string MetaAttributeId { get; set; } = string.Empty;

    /// <summary>
    /// Строковый идентификатор определения параметра.
    /// </summary>
    public string ParameterDefinitionId { get; set; } = string.Empty;

    /// <summary>
    /// Устанавливаемое значение параметра.
    /// </summary>
    public string ParameterValue { get; set; } = string.Empty;
}
