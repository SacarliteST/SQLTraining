namespace SqlTraining.Contracts.DbmsDictionary;

/// <summary>
/// Модель запроса на обновление существующей записи в справочнике СУБД.
/// </summary>
public sealed class UpdateDbmsDictionaryRequest
{
    /// <summary>
    /// Человекочитаемое наименование СУБД (например, "PostgreSQL 14").
    /// </summary>
    public string DbmsName { get; set; } = string.Empty;

    /// <summary>
    /// Системное наименование СУБД для внутренней логики (например, "postgresql").
    /// </summary>
    public string DbmsSystemName { get; set; } = string.Empty;
}
