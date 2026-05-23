namespace SqlTraining.Contracts.PhysicalType;

/// <summary>
/// Модель запроса на регистрацию нового физического типа данных для СУБД.
/// </summary>
public sealed class CreatePhysicalTypeRequest
{
    /// <summary>
    /// Строковый идентификатор СУБД из справочника, к которой привязывается тип.
    /// </summary>
    public string DbmsId { get; set; } = string.Empty;

    /// <summary>
    /// Официальное наименование типа данных в синтаксисе СУБД (например, 'VARCHAR', 'JSONB').
    /// </summary>
    public string TypeName { get; set; } = string.Empty;
}
