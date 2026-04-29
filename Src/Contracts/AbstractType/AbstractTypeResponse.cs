namespace SqlTraining.Contracts.AbstractType;

/// <summary>
/// Модель ответа с информацией об абстрактном типе данных.
/// </summary>
public class AbstractTypeResponse
{
    /// <summary>
    /// Уникальный строковый идентификатор.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Наименование абстрактного типа.
    /// </summary>
    public string TypeName { get; set; } = string.Empty;

    /// <summary>
    /// Описание абстрактного типа.
    /// </summary>
    public string? Description { get; set; }
}
