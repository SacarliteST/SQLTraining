using SqlTraining.Application.Features.Queries.Commands;
using SqlTraining.Application.Features.Queries.DTOs;
using SqlTraining.Contracts.Attempt;

namespace SqlTraining.Web.Attempt;

/// <summary>
/// Методы расширения для маппинга контрактов попыток.
/// </summary>
internal static class AttemptMapperExtensions
{
    /// <summary>
    /// Конвертирует DTO из Application-слоя в Response для API.
    /// </summary>
    public static AttemptResponse ToResponse(this AttemptDto dto)
    {
        return new AttemptResponse
        {
            Id = dto.Id,
            UserId = dto.UserId,
            IsSuccess = dto.IsSuccess,
            StartAttempt = dto.StartAttempt,
            EndAttempt = dto.EndAttempt,
            TaskId = dto.TaskId,
            QueryId = dto.QueryId
        };
    }

    /// <summary>
    /// Конвертирует Request из API в команду создания для Application-слоя.
    /// </summary>
    public static CreateAttemptCommand ToCreateCommand(this CreateAttemptRequest request)
    {
        return new CreateAttemptCommand(
            IsSuccess: request.IsSuccess,
            StartAttempt: request.StartAttempt,
            EndAttempt: request.EndAttempt,
            TaskId: request.TaskId,
            QueryId: request.QueryId);
    }

    /// <summary>
    /// Конвертирует Request из API в команду обновления для Application-слоя.
    /// </summary>
    public static UpdateAttemptCommand ToUpdateCommand(this UpdateAttemptRequest request, string id)
    {
        return new UpdateAttemptCommand(
            Id: id,
            IsSuccess: request.IsSuccess,
            EndAttempt: request.EndAttempt);
    }
}
