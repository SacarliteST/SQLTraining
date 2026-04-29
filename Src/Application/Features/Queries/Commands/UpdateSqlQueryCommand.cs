namespace SqlTraining.Application.Features.Queries.Commands;

/// <summary>
/// Команда на обновление текста или правил валидации существующего эталонного запроса.
/// </summary>
/// <param name="Id">Идентификатор обновляемого эталонного запроса.</param>
/// <param name="QueryText">Новый или исправленный текст SQL-запроса.</param>
/// <param name="StrictColumnOrder">Обновленное требование к строгости порядка столбцов.</param>
/// <param name="StrictRowOrder">Обновленное требование к строгости порядка строк.</param>
public sealed record UpdateSqlQueryCommand(string Id, string QueryText, bool StrictColumnOrder, bool StrictRowOrder);
