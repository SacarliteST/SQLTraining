using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Contracts.DbmsDictionary;

namespace SqlTraining.Web.DbmsDictionaries;

/// <summary>
/// Методы расширения для маппинга контрактов справочника СУБД.
/// </summary>
internal static class DbmsDictionaryMapperExtensions
{
    /// <summary>
    /// Конвертирует DTO из Application-слоя в Response для API.
    /// </summary>
    public static DbmsDictionaryResponse ToResponse(this DbmsDictionaryDto dto)
    {
        return new DbmsDictionaryResponse
        {
            Id = dto.Id,
            DbmsName = dto.DbmsName,
            DbmsSystemName = dto.DbmsSystemName
        };
    }

    /// <summary>
    /// Конвертирует Request из API в команду создания для Application-слоя.
    /// </summary>
    public static CreateDbmsDictionaryCommand ToCreateCommand(this CreateDbmsDictionaryRequest request)
    {
        return new CreateDbmsDictionaryCommand(
            DbmsName: request.DbmsName,
            DbmsSystemName: request.DbmsSystemName);
    }

    /// <summary>
    /// Конвертирует Request из API в команду обновления для Application-слоя.
    /// </summary>
    public static UpdateDbmsDictionaryCommand ToUpdateCommand(this UpdateDbmsDictionaryRequest request, string id)
    {
        return new UpdateDbmsDictionaryCommand(
            Id: id,
            DbmsName: request.DbmsName,
            DbmsSystemName: request.DbmsSystemName);
    }
}
