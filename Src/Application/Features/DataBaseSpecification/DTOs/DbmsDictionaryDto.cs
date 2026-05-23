namespace SqlTraining.Application.Features.DataBaseSpecification.DTOs;

/// <summary>
/// Объект передачи данных для справочника СУБД.
/// </summary>
/// <param name="Id">Уникальный идентификатор записи СУБД.</param>
/// <param name="DbmsName">Человекочитаемое наименование СУБД (например, "PostgreSQL 14")[cite: 10].</param>
/// <param name="DbmsSystemName">Системное наименование СУБД для внутренней логики (например, "postgresql")[cite: 10].</param>
public record DbmsDictionaryDto(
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
