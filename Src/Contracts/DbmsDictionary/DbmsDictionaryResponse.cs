namespace SqlTraining.Contracts.DbmsDictionary;

/// <summary>
/// Модель ответа с информацией о СУБД из справочника.
/// </summary>
public class DbmsDictionaryResponse
{
    /// <summary>
    /// Уникальный строковый идентификатор записи СУБД.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Человекочитаемое наименование СУБД.
    /// </summary>
    public string DbmsName { get; set; } = string.Empty;

    /// <summary>
    /// Системное наименование СУБД.
    /// </summary>
    public string DbmsSystemName { get; set; } = string.Empty;
}
