namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary>
/// Команда на обновление существующей записи в справочнике СУБД.
/// </summary>
/// <param name="Id">Идентификатор обновляемой записи СУБД.</param>
/// <param name="DbmsName">Новое человекочитаемое наименование СУБД.</param>
/// <param name="DbmsSystemName">Новое системное наименование СУБД.</param>
public sealed record UpdateDbmsDictionaryCommand(
    string Id,
    string DbmsName,
    string DbmsSystemName);
