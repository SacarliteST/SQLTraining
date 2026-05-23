namespace SqlTraining.Application.Features.Tasks.Commands;

/// <summary>
/// Команда на изменение параметров существующей песочницы.
/// </summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="DbName">Новое имя БД (если изменилось).</param>
/// <param name="Description">Обновленное описание.</param>
/// <param name="IsReadOnly">Новый режим доступа.</param>
public sealed record UpdateTargetDbCommand(string Id, string DbName, string? Description, bool IsReadOnly);
