namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary>
/// Команда на создание новой строки данных (якоря).
/// </summary>
/// <param name="MetaTableId">Идентификатор целевой мета-таблицы.</param>
/// <param name="SortOrder">Начальный порядок сортировки строки.</param>
public sealed record CreateDataRecordCommand(
    string MetaTableId,
    int? SortOrder);
