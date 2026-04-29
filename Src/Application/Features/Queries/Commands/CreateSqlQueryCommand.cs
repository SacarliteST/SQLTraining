namespace SqlTraining.Application.Features.Queries.Commands;

/// <summary>
/// Команда на создание эталонного SQL-запроса, с которым будут сравниваться решения пользователей.
/// </summary>
/// <param name="QueryText">Полный текст SQL-запроса (SELECT). Должен быть валидным для целевой песочницы.</param>
/// <param name="StrictColumnOrder">Флаг, определяющий, критичен ли порядок столбцов в результате запроса для успешной проверки.</param>
/// <param name="StrictRowOrder">Флаг, определяющий, должен ли порядок строк в ответе пользователя строго совпадать с эталонным (важно для задач на ORDER BY).</param>
public sealed record CreateSqlQueryCommand(string QueryText, bool StrictColumnOrder, bool StrictRowOrder);
