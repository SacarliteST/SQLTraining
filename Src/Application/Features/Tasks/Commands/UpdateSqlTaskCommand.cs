namespace SqlTraining.Application.Features.Tasks.Commands;

/// <summary>
/// Команда на обновление существующих данных задания.
/// </summary>
/// <param name="Id">Строковый идентификатор обновляемого задания.</param>
/// <param name="TaskName">Новое название задания.</param>
/// <param name="TaskText">Новый текст (условие) задания.</param>
/// <param name="DifficultyLevel">Новый уровень сложности.</param>
public sealed record UpdateSqlTaskCommand(
    string Id,
    string TaskName,
    string TaskText,
    short DifficultyLevel
);
