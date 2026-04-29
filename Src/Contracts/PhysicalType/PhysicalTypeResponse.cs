namespace SqlTraining.Contracts.PhysicalType;

/// <summary>
/// Модель ответа с информацией о физическом типе данных СУБД.
/// </summary>
public class PhysicalTypeResponse
{
    /// <summary>
    /// Уникальный строковый идентификатор физического типа.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор СУБД, к которой принадлежит тип.
    /// </summary>
    public string DbmsId { get; set; } = string.Empty;

    /// <summary>
    /// Системное наименование типа (например, VARCHAR).
    /// </summary>
    public string TypeName { get; set; } = string.Empty;
}
