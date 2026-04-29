namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary>
/// Команда на обновление существующего значения ячейки.
/// </summary>
/// <param name="Id">Идентификатор обновляемой ячейки.</param>
/// <param name="TextValue">Новое текстовое значение ячейки.</param>
public sealed record UpdateCellValueCommand(
    string Id,
    string? TextValue);
