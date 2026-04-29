using SqlTraining.Domain.Common;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Domain;

/// <summary>
/// Значение конкретной ячейки данных (атомарный элемент EAV).
/// </summary>
public sealed class CellValue : AuditableEntity<CellValueId, IdentityUserId>
{
    /// <summary>
    /// Идентификатор строки данных (якоря).
    /// </summary>
    public DataRecordId DataRecordId { get; private set; }

    /// <summary>
    /// Идентификатор мета-атрибута (колонки).
    /// </summary>
    public MetaAttributeId MetaAttributeId { get; private set; }

    /// <summary>
    /// Строковое представление значения в ячейке.
    /// </summary>
    public string? TextValue { get; private set; }

    /// <summary>
    /// Навигационное свойство строки данных.
    /// </summary>
    public DataRecord DataRecord { get; private set; } = default!;

    /// <summary>
    /// Навигационное свойство мета-атрибута.
    /// </summary>
    public MetaAttribute MetaAttribute { get; private set; } = default!;

    private CellValue(
        CellValueId id,
        DataRecordId dataRecordId,
        MetaAttributeId metaAttributeId,
        string? textValue) : base(id)
    {
        DataRecordId = dataRecordId;
        MetaAttributeId = metaAttributeId;
        TextValue = textValue;
    }

    /// <summary>
    /// Создает новое значение ячейки.
    /// </summary>
    public static CellValue Create(
        CellValueId? id,
        DataRecordId dataRecordId,
        MetaAttributeId metaAttributeId,
        string? textValue,
        IdentityUserId creatorId)
    {
        var cell = new CellValue(id ?? CellValueId.New(), dataRecordId, metaAttributeId, textValue);
        cell.SetCreated(creatorId, DateTimeOffset.UtcNow);
        return cell;
    }

    /// <summary>
    /// Обновляет содержимое ячейки.
    /// </summary>
    public void Update(string? textValue, IdentityUserId updaterId)
    {
        TextValue = textValue;
        SetUpdated(updaterId, DateTimeOffset.UtcNow);
    }
}
