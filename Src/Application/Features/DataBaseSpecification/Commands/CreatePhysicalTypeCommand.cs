namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary>
/// Команда для регистрации нового физического типа данных в справочнике СУБД.
/// </summary>
/// <param name="DbmsId">Строковый идентификатор СУБД (например, 'sql-dbms-pg'). Должен указывать на существующую запись в справочнике СУБД.</param>
/// <param name="TypeName">Официальное наименование типа данных в синтаксисе СУБД (например, 'VARCHAR', 'JSONB', 'SERIAL').</param>
public sealed record CreatePhysicalTypeCommand(string DbmsId, string TypeName);
