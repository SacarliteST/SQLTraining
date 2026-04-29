namespace SqlTraining.Contracts.AbstractType;

/// <summary>
/// Модель запроса на создание или обновление абстрактного типа данных.
/// </summary>
public sealed class CreateOrUpdateAbstractTypeRequest
{
    /// <summary>
    /// Наименование абстрактного типа (например, "Строка", "Целое число").
    /// </summary>
    public string TypeName { get; set; } = string.Empty;

    /// <summary>
    /// Описание назначения абстрактного типа данных.
    /// </summary>
    public string? Description { get; set; }
}
