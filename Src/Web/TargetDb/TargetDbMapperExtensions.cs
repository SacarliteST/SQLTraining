using SqlTraining.Application.Features.Tasks.Commands;
using SqlTraining.Application.Features.Tasks.DTOs;
using SqlTraining.Contracts.TargetDb;

namespace SqlTraining.Web.TargetDb;

/// <summary>
/// Методы расширения для маппинга контрактов целевых баз данных.
/// </summary>
internal static class TargetDbMapperExtensions
{
    /// <summary>
    /// Конвертирует DTO из Application-слоя в Response для API.
    /// </summary>
    public static TargetDbResponse ToResponse(this TargetDbDto dto)
    {
        return new TargetDbResponse
        {
            Id = dto.Id,
            DbmsId = dto.DbmsId,
            DbName = dto.DbName,
            Description = dto.Description,
            IsReadOnly = dto.IsReadOnly
        };
    }

    /// <summary>
    /// Конвертирует Request из API в команду создания для Application-слоя.
    /// </summary>
    public static CreateTargetDbCommand ToCreateCommand(this CreateTargetDbRequest request)
    {
        return new CreateTargetDbCommand(
            DbmsId: request.DbmsId,
            DbName: request.DbName,
            Description: request.Description,
            IsReadOnly: request.IsReadOnly);
    }

    /// <summary>
    /// Конвертирует Request из API в команду обновления для Application-слоя.
    /// </summary>
    public static UpdateTargetDbCommand ToUpdateCommand(this UpdateTargetDbRequest request, string id)
    {
        return new UpdateTargetDbCommand(
            Id: id,
            DbName: request.DbName,
            Description: request.Description,
            IsReadOnly: request.IsReadOnly);
    }
}
