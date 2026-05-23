using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Contracts.DbmsDictionary;

namespace SqlTraining.Web.DbmsDictionaries;

/// <summary>
/// Методы расширения для маппинга контрактов справочника СУБД.
/// </summary>
internal static class DbmsDictionaryMapperExtensions
{
    public static DbmsDictionaryResponse ToResponse(this DbmsDictionaryDto dto)
    {
        return new DbmsDictionaryResponse
        {
            Id = dto.Id,
            DbmsName = dto.DbmsName,
            DbmsSystemName = dto.DbmsSystemName,
            DockerImage = dto.DockerImage,
            DefaultPort = dto.DefaultPort,
            DefaultDatabase = dto.DefaultDatabase,
            DefaultUsername = dto.DefaultUsername,
            DefaultPassword = dto.DefaultPassword
        };
    }

    public static CreateDbmsDictionaryCommand ToCreateCommand(this CreateDbmsDictionaryRequest request)
    {
        return new CreateDbmsDictionaryCommand(
            DbmsName: request.DbmsName!,
            DbmsSystemName:  request.DbmsSystemName!,
            DockerImage: request.DockerImage!,
            DefaultPort: int.Parse(request.DefaultPort!),
            EnvUserKey: request.EnvUserKey!,
            EnvPasswordKey: request.EnvPasswordKey!,
            EnvDatabaseKey: request.EnvDatabaseKey!,
            ExtraEnvConfig: request.ExtraEnvConfig,
            DefaultDatabase: request.DefaultDatabase!,
            DefaultUsername: request.DefaultUsername!,
            DefaultPassword: request.DefaultPassword!
        );
    }

    public static UpdateDbmsDictionaryCommand ToUpdateCommand(this UpdateDbmsDictionaryRequest request, string id)
    {
        return new UpdateDbmsDictionaryCommand(
            Id: id,
            DbmsName: request.DbmsName!,
            DbmsSystemName: request.DbmsSystemName!,
            DockerImage: request.DockerImage!,
            DefaultPort: int.Parse(request.DefaultPort!),
            EnvUserKey: request.EnvUserKey!,
            EnvPasswordKey: request.EnvPasswordKey!,
            EnvDatabaseKey: request.EnvDatabaseKey!,
            ExtraEnvConfig: request.ExtraEnvConfig,
            DefaultDatabase: request.DefaultDatabase!,
            DefaultUsername: request.DefaultUsername!,
            DefaultPassword: request.DefaultPassword!
        );
    }
}
