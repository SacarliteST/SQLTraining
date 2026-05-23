using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Contracts.MetaTable;

namespace SqlTraining.Web.MetaTable;

/// <summary>
/// Методы расширения для маппинга контрактов мета-таблиц.
/// </summary>
internal static class MetaTableMapperExtensions
{
    /// <summary>
    /// Конвертирует DTO из Application-слоя в Response для API.
    /// </summary>
    public static MetaTableResponse ToResponse(this MetaTableDto dto)
    {
        return new MetaTableResponse
        {
            Id = dto.Id,
            TargetDbId = dto.TargetDbId,
            TableName = dto.TableName,
            Description = dto.Description
        };
    }

    /// <summary>
    /// Конвертирует Request из API в команду создания для Application-слоя.
    /// </summary>
    public static CreateMetaTableCommand ToCreateCommand(this CreateMetaTableRequest request)
    {
        return new CreateMetaTableCommand(
            TargetDbId: request.TargetDbId,
            TableName: request.TableName,
            Description: request.Description);
    }

    /// <summary>
    /// Конвертирует Request из API в команду обновления для Application-слоя.
    /// </summary>
    public static UpdateMetaTableCommand ToUpdateCommand(this UpdateMetaTableRequest request, string id)
    {
        return new UpdateMetaTableCommand(
            Id: id,
            TableName: request.TableName,
            Description: request.Description);
    }
}
