namespace SqlTraining.Contracts.MetaAttribute;

/// <summary>
/// Модель ответа с информацией о мета-атрибуте (колонке).
/// </summary>
public class MetaAttributeResponse
{
    /// <summary>
    /// Уникальный строковый идентификатор атрибута.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор мета-таблицы.
    /// </summary>
    public string MetaTableId { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор абстрактного типа данных.
    /// </summary>
    public string AbstractTypeId { get; set; } = string.Empty;

    /// <summary>
    /// Наименование колонки.
    /// </summary>
    public string AttributeName { get; set; } = string.Empty;

    /// <summary>
    /// Является ли первичным ключом.
    /// </summary>
    public bool IsPrimaryKey { get; set; }

    /// <summary>
    /// Является ли обязательным (NOT NULL).
    /// </summary>
    public bool IsRequired { get; set; }

    /// <summary>
    /// Порядок сортировки.
    /// </summary>
    public short SortOrder { get; set; }
}
