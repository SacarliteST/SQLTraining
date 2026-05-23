using SqlTraining.Domain.Common;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Domain;

/// <summary>
/// Якорь строки данных для модели EAV (Entity-Attribute-Value).
/// </summary>
public sealed class DataRecord : AuditableEntity<DataRecordId, IdentityUserId>
{
    /// <summary>
    /// Идентификатор мета-таблицы, к которой относится данная строка.
    /// </summary>
    public MetaTableId MetaTableId { get; private set; }

    /// <summary>
    /// Порядок сортировки строки (опционально).
    /// </summary>
    public int? SortOrder { get; private set; }

    /// <summary>
    /// Навигационное свойство мета-таблицы.
    /// </summary>
    public MetaTable MetaTable { get; private set; } = default!;

    private readonly List<CellValue> cellValues = [];

    /// <summary>
    /// Значения ячеек (колонок), привязанные к этой строке.
    /// </summary>
    public IReadOnlyCollection<CellValue> CellValues => cellValues.AsReadOnly();

    private DataRecord(DataRecordId id, MetaTableId metaTableId, int? sortOrder) : base(id)
    {
        MetaTableId = metaTableId;
        SortOrder = sortOrder;
    }

    /// <summary>
    /// Создает новую строку данных (якорь).
    /// </summary>
    public static DataRecord Create(
        DataRecordId? id,
        MetaTableId metaTableId,
        int? sortOrder,
        IdentityUserId creatorId)
    {
        var record = new DataRecord(id ?? DataRecordId.New(), metaTableId, sortOrder);
        record.SetCreated(creatorId, DateTimeOffset.UtcNow);
        return record;
    }

    /// <summary>
    /// Обновляет порядок сортировки строки.
    /// </summary>
    public void Update(int? sortOrder, IdentityUserId updaterId)
    {
        SortOrder = sortOrder;
        SetUpdated(updaterId, DateTimeOffset.UtcNow);
    }
}
