namespace SqlTraining.Application.Features.Tasks.DTOs;

/// <summary>
/// Информация о целевой базе данных (песочнице) для выполнения SQL-заданий.
/// </summary>
/// <param name="Id">Идентификатор песочницы с префиксом 'sql-target-db'.</param>
/// <param name="DbmsId">Ссылка на тип СУБД (PostgreSQL, MSSQL и т.д.).</param>
/// <param name="DbName">Техническое имя базы данных в кластере.</param>
/// <param name="Description">Краткое описание структуры или предназначения БД.</param>
/// <param name="IsReadOnly">Если true, любые модифицирующие запросы пользователя будут блокироваться.</param>
public sealed record TargetDbDto(string Id, string DbmsId, string DbName, string? Description, bool IsReadOnly);
