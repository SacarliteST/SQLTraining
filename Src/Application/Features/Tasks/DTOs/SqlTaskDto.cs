namespace SqlTraining.Application.Features.Tasks.DTOs;

/// <summary>
/// Объект передачи данных (DTO) для задания SQL-тренажера.
/// Возвращается клиентскому приложению.
/// </summary>
/// <param name="Id">Уникальный строковый идентификатор задания.</param>
/// <param name="TargetDbId">Строковый идентификатор целевой базы данных (песочницы).</param>
/// <param name="TopicId">Строковый идентификатор темы, к которой привязано задание.</param>
/// <param name="SqlQueryId">Строковый идентификатор эталонного запроса для проверки.</param>
/// <param name="TaskName">Наименование задания.</param>
/// <param name="TaskText">Текст (условие) задания.</param>
/// <param name="DifficultyLevel">Уровень сложности задания (например, от 1 до 10).</param>
public sealed record SqlTaskDto(
    string Id,
    string TargetDbId,
    string TopicId,
    string SqlQueryId,
    string TaskName,
    string TaskText,
    short DifficultyLevel
);
