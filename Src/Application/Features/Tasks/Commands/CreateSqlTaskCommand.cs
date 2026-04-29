namespace SqlTraining.Application.Features.Tasks.Commands;

/// <summary>
/// Команда на создание нового задания SQL-тренажера.
/// </summary>
/// <param name="TargetDbId">Строковый идентификатор целевой базы данных.</param>
/// <param name="TopicId">Строковый идентификатор темы (раздела).</param>
/// <param name="ReferenceQueryId">Строковый идентификатор эталонного запроса.</param>
/// <param name="TaskName">Название создаваемого задания.</param>
/// <param name="TaskText">Текст (условие) создаваемого задания.</param>
/// <param name="DifficultyLevel">Уровень сложности.</param>
public sealed record CreateSqlTaskCommand(
    string TargetDbId,
    string TopicId,
    string ReferenceQueryId,
    string TaskName,
    string TaskText,
    short DifficultyLevel
);
