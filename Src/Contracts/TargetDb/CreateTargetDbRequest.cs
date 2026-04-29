namespace SqlTraining.Contracts.TargetDb;

/// <summary>
/// Модель запроса на регистрацию новой целевой базы данных (песочницы).
/// </summary>
public sealed class CreateTargetDbRequest
{
    /// <summary>
    /// Строковый идентификатор СУБД из справочника.
    /// </summary>
    public string DbmsId { get; set; } = string.Empty;

    /// <summary>
    /// Наименование базы данных (техническое имя в кластере).
    /// </summary>
    public string DbName { get; set; } = string.Empty;

    /// <summary>
    /// Опциональное описание для администраторов.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Режим доступа к данным (если true — модифицирующие запросы запрещены).
    /// </summary>
    public bool IsReadOnly { get; set; }
}
