namespace SqlTraining.Application.Features.DataBaseSpecification.Commands;

/// <summary>
/// Команда на создание новой записи в справочнике СУБД.
/// </summary>
/// <param name="DbmsName">Человекочитаемое наименование СУБД.</param>
/// <param name="DbmsSystemName">Системное наименование СУБД.</param>
public record CreateDbmsDictionaryCommand(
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
