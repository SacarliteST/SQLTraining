using SqlTraining.Domain.Common;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Domain;

/// <summary>
/// Описание мета-колонки (атрибута) в таблице.
/// </summary>
public sealed class MetaAttribute : AuditableEntity<MetaAttributeId, IdentityUserId>
{
    /// <summary>
    /// Идентификатор таблицы, к которой принадлежит атрибут.
    /// </summary>
    public MetaTableId MetaTableId { get; private set; }

    /// <summary>
    /// Идентификатор абстрактного типа данных колонки.
    /// </summary>
    public AbstractTypeId AbstractTypeId { get; private set; }

    /// <summary>
    /// Наименование колонки в базе данных.
    /// </summary>
    public string AttributeName { get; private set; }

    /// <summary>
    /// Флаг, указывающий, является ли колонка первичным ключом.
    /// </summary>
    public bool IsPrimaryKey { get; private set; }

    /// <summary>
    /// Флаг, указывающий на обязательность заполнения (NOT NULL).
    /// </summary>
    public bool IsRequired { get; private set; }

    /// <summary>
    /// Порядок отображения или генерации колонки.
    /// </summary>
    public short SortOrder { get; private set; }

    /// <summary>
    /// Навигационное свойство мета-таблицы.
    /// </summary>
    public MetaTable MetaTable { get; private set; } = default!;

    /// <summary>
    /// Навигационное свойство абстрактного типа.
    /// </summary>
    public AbstractType AbstractType { get; private set; } = default!;

    private readonly List<CellValue> cellValues = [];

    /// <summary>
    /// Коллекция значений данных (EAV-ячеек) для этого атрибута.
    /// </summary>
    public IReadOnlyCollection<CellValue> CellValues => cellValues.AsReadOnly();

    private MetaAttribute(
        MetaAttributeId id,
        MetaTableId metaTableId,
        AbstractTypeId abstractTypeId,
        string attributeName,
        bool isPrimaryKey,
        bool isRequired,
        short sortOrder) : base(id)
    {
        MetaTableId = metaTableId;
        AbstractTypeId = abstractTypeId;
        AttributeName = attributeName;
        IsPrimaryKey = isPrimaryKey;
        IsRequired = isRequired;
        SortOrder = sortOrder;
    }

    /// <summary>
    /// Создает описание нового атрибута.
    /// </summary>
    public static MetaAttribute Create(
        MetaAttributeId? id,
        MetaTableId metaTableId,
        AbstractTypeId abstractTypeId,
        string attributeName,
        bool isPrimaryKey,
        bool isRequired,
        short sortOrder,
        IdentityUserId creatorId)
    {
        var attribute = new MetaAttribute(
            id ?? MetaAttributeId.New(),
            metaTableId,
            abstractTypeId,
            attributeName,
            isPrimaryKey,
            isRequired,
            sortOrder);

        attribute.SetCreated(creatorId, DateTimeOffset.UtcNow);
        return attribute;
    }

    /// <summary>
    /// Обновляет параметры атрибута.
    /// </summary>
    public void Update(
        string attributeName,
        bool isPrimaryKey,
        bool isRequired,
        short sortOrder,
        IdentityUserId updaterId)
    {
        AttributeName = attributeName;
        IsPrimaryKey = isPrimaryKey;
        IsRequired = isRequired;
        SortOrder = sortOrder;

        SetUpdated(updaterId, DateTimeOffset.UtcNow);
    }
}
