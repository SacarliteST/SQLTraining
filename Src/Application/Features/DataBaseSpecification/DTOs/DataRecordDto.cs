namespace SqlTraining.Application.Features.DataBaseSpecification.DTOs;

/// <summary>
/// Объект передачи данных для якоря строки данных (EAV).
/// </summary>
/// <param name="Id">Уникальный идентификатор строки данных.</param>
/// <param name="MetaTableId">Идентификатор мета-таблицы, к которой относится строка.</param>
/// <param name="SortOrder">Порядок сортировки строки (может быть null).</param>
public sealed record DataRecordDto(
    string Id,
    string MetaTableId,
    int? SortOrder);
