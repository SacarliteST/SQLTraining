namespace SqlPenitrator.Domain;

/// <summary>
/// Мета-колонка (Атрибут)
/// </summary>
public sealed class MetaAttribute
{
    public Guid Id { get; private set; }
    public Guid MetaTableId { get; private set; }
    public Guid AbstractTypeId { get; private set; }
    public string AttributeName { get; private set; } = string.Empty;
    public bool IsPrimaryKey { get; private set; }
    public bool IsRequired { get; private set; }
    public short SortOrder { get; private set; }

    // Navigation properties
    public MetaTable MetaTable { get; private set; } = null!;
    public AbstractType AbstractType { get; private set; } = null!;

    private readonly List<CellValue> cellValues = [];
    public IReadOnlyCollection<CellValue> CellValues => cellValues.AsReadOnly();

    private MetaAttribute(Guid? id, Guid metaTableId, Guid abstractTypeId, string attributeName, bool isPrimaryKey, bool isRequired, short sortOrder)
    {
        Id = id ?? Guid.NewGuid();
        MetaTableId = metaTableId;
        AbstractTypeId = abstractTypeId;
        AttributeName = attributeName;
        IsPrimaryKey = isPrimaryKey;
        IsRequired = isRequired;
        SortOrder = sortOrder;
    }

    public static MetaAttribute Create(Guid? id, Guid metaTableId, Guid abstractTypeId, string attributeName, bool isPrimaryKey, bool isRequired, short sortOrder)
    {
        return new(id, metaTableId, abstractTypeId, attributeName, isPrimaryKey, isRequired, sortOrder);
    }

    public void Update(string attributeName, bool isPrimaryKey, bool isRequired, short sortOrder)
    {
        AttributeName = attributeName;
        IsPrimaryKey = isPrimaryKey;
        IsRequired = isRequired;
        SortOrder = sortOrder;
    }
}
