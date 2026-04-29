namespace SqlTraining.Contracts.PhysicalType;

/// <summary>
/// Модель запроса на изменение параметров существующего физического типа данных.
/// </summary>
public sealed class UpdatePhysicalTypeRequest
{
    /// <summary>
    /// Новое наименование типа данных.
    /// </summary>
    public string TypeName { get; set; } = string.Empty;
}
