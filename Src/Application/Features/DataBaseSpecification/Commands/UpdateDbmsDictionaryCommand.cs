namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary>
/// Команда на обновление существующей записи в справочнике СУБД.
/// </summary>
/// <param name="Id">Идентификатор обновляемой записи СУБД.</param>
/// <param name="DbmsName">Новое человекочитаемое наименование СУБД.</param>
/// <param name="DbmsSystemName">Новое системное наименование СУБД.</param>
public record UpdateDbmsDictionaryCommand(
    string Id,
    string DbmsName,
    string DbmsSystemName,
    string DockerImage,
    int DefaultPort,
    string EnvUserKey,
    string EnvPasswordKey,
    string EnvDatabaseKey,
    string? ExtraEnvConfig,
    string DefaultDatabase,
    string DefaultUsername,
    string DefaultPassword
);
