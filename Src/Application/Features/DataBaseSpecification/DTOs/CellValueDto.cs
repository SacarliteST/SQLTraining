namespace SqlTraining.Application.Features.DataBaseSpecification.DTOs;

/// <summary>
/// Объект передачи данных для конкретной ячейки (атомарного значения EAV).
/// </summary>
/// <param name="Id">Уникальный идентификатор значения ячейки.</param>
/// <param name="DataRecordId">Идентификатор родительской строки данных (якоря).</param>
/// <param name="MetaAttributeId">Идентификатор колонки (мета-атрибута).</param>
/// <param name="TextValue">Строковое представление хранимого значения.</param>
public sealed record CellValueDto(
    string Id,
    string DataRecordId,
    string MetaAttributeId,
    string? TextValue);
