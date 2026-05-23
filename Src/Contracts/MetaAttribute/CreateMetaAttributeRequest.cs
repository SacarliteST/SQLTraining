namespace SqlTraining.Contracts.MetaAttribute;

/// <summary>
/// Модель запроса на создание нового мета-атрибута (колонки).
/// </summary>
public sealed class CreateMetaAttributeRequest
{
    /// <summary>
    /// Строковый идентификатор таблицы, к которой принадлежит атрибут.
    /// </summary>
    public string MetaTableId { get; set; } = string.Empty;

    /// <summary>
    /// Строковый идентификатор абстрактного типа данных колонки.
    /// </summary>
    public string AbstractTypeId { get; set; } = string.Empty;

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
