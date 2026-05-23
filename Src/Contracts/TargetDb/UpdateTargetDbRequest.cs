namespace SqlTraining.Contracts.TargetDb;

/// <summary>
/// Модель запроса на изменение параметров существующей песочницы.
/// </summary>
public sealed class UpdateTargetDbRequest
{
    /// <summary>
    /// Новое имя базы данных (если оно изменилось в кластере).
    /// </summary>
    public string DbName { get; set; } = string.Empty;

    /// <summary>
    /// Обновленное описание.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Новый режим доступа.
    /// </summary>
    public bool IsReadOnly { get; set; }
}
