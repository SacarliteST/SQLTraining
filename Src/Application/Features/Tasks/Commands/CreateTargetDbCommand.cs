namespace SqlTraining.Application.Features.Tasks.Commands;

/// <summary>
/// Команда на регистрацию новой целевой базы данных.
/// </summary>
/// <param name="DbmsId">ID СУБД из справочника. Обязательное поле.</param>
/// <param name="DbName">Наименование БД. Должно соответствовать имени в СУБД.</param>
/// <param name="Description">Опциональное описание для администраторов.</param>
/// <param name="IsReadOnly">Режим доступа к данным.</param>
public sealed record CreateTargetDbCommand(string DbmsId, string DbName, string? Description, bool IsReadOnly);
