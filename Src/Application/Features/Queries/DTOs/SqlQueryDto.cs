namespace SqlTraining.Application.Features.Queries.DTOs;

/// <summary>
/// Объект передачи данных для эталонного запроса.
/// </summary>
/// <param name="Id">Идентификатор запроса.</param>
/// <param name="QueryText">SQL текст эталона.</param>
/// <param name="StrictColumnOrder">Флаг строгого порядка колонок.</param>
/// <param name="StrictRowOrder">Флаг строгого порядка строк.</param>
public sealed record SqlQueryDto(string Id, string QueryText, bool StrictColumnOrder, bool StrictRowOrder);
