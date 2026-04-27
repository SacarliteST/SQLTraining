namespace SqlPenitrator.Domain;

/// <summary>
/// Якорь строки (EAV)
/// </summary>
public sealed class DataRecord
{
    public Guid Id { get; private set; }
    public Guid MetaTableId { get; private set; }
    public int? SortOrder { get; private set; }

    // Navigation properties
    public MetaTable MetaTable { get; private set; } = null!;

    private readonly List<CellValue> cellValues = [];
    public IReadOnlyCollection<CellValue> CellValues => cellValues.AsReadOnly();

    private DataRecord(Guid? id, Guid metaTableId, int? sortOrder)
    {
        Id = id ?? Guid.NewGuid();
        MetaTableId = metaTableId;
        SortOrder = sortOrder;
    }

    public static DataRecord Create(Guid? id, Guid metaTableId, int? sortOrder)
    {
        return new(id, metaTableId, sortOrder);
    }

    /// <summary>
    /// Обновить порядок сортировки строки
    /// </summary>
    public void Update(int? sortOrder)
    {
        SortOrder = sortOrder;
    }
}
