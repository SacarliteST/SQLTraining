namespace SqlTraining.Contracts.AttributeParameterValue;

/// <summary>
/// Модель запроса на обновление существующего значения параметра атрибута.
/// </summary>
public sealed class UpdateAttributeParameterValueRequest
{
    /// <summary>
    /// Новое устанавливаемое значение параметра.
    /// </summary>
    public string ParameterValue { get; set; } = string.Empty;
}
