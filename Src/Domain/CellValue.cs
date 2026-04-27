namespace SqlPenitrator.Domain;

/// <summary>
/// Значение ячейки (EAV)
/// </summary>
public sealed class CellValue
{
    public Guid Id { get; private set; }
    public Guid DataRecordId { get; private set; }
    public Guid MetaAttributeId { get; private set; }
    public string? TextValue { get; private set; }

    // Navigation properties
    public DataRecord DataRecord { get; private set; } = null!;
    public MetaAttribute MetaAttribute { get; private set; } = null!;

    private CellValue(Guid? id, Guid dataRecordId, Guid metaAttributeId, string? textValue)
    {
        Id = id ?? Guid.NewGuid();
        DataRecordId = dataRecordId;
        MetaAttributeId = metaAttributeId;
        TextValue = textValue;
    }

    public static CellValue Create(Guid? id, Guid dataRecordId, Guid metaAttributeId, string? textValue)
    {
        return new(id, dataRecordId, metaAttributeId, textValue);
    }

    /// <summary>
    /// Обновить содержимое ячейки (переименовано в Update для единообразия)
    /// </summary>
    public void Update(string? textValue)
    {
        TextValue = textValue;
    }
}
