namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary>
/// Команда на создание нового значения в ячейке данных.
/// </summary>
/// <param name="DataRecordId">Связь со строкой данных.</param>
/// <param name="MetaAttributeId">Связь с мета-атрибутом (колонкой).</param>
/// <param name="TextValue">Сохраняемое текстовое значение.</param>
public sealed record CreateCellValueCommand(
    string DataRecordId,
    string MetaAttributeId,
    string? TextValue);
