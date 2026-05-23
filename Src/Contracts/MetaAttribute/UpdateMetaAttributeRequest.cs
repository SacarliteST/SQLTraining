namespace SqlTraining.Contracts.MetaAttribute;

/// <summary>
/// Модель запроса на обновление существующего мета-атрибута.
/// </summary>
public sealed class UpdateMetaAttributeRequest
{
    /// <summary>
    /// Наименование колонки в базе данных.
    /// </summary>
    public string AttributeName { get; set; } = string.Empty;

    /// <summary>
    /// Флаг, указывающий, является ли колонка первичным ключом.
    /// </summary>
    public bool IsPrimaryKey { get; set; }

    /// <summary>
    /// Флаг, указывающий на обязательность заполнения (NOT NULL).
    /// </summary>
    public bool IsRequired { get; set; }

    /// <summary>
    /// Порядок отображения или генерации колонки.
    /// </summary>
    public short SortOrder { get; set; }
}
