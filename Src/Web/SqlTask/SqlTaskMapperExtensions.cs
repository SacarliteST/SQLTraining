using SqlTraining.Application.Features.Tasks.Commands;
using SqlTraining.Application.Features.Tasks.DTOs;
using SqlTraining.Contracts.SqlTask;

namespace SqlTraining.Web.SqlTask;

/// <summary>
/// Методы расширения для маппинга контрактов заданий SQL-тренажера.
/// </summary>
internal static class SqlTaskMapperExtensions
{
    /// <summary>
    /// Конвертирует DTO из Application-слоя в Response для API.
    /// </summary>
    public static SqlTaskResponse ToResponse(this SqlTaskDto dto)
    {
        return new SqlTaskResponse
        {
            Id = dto.Id,
            TargetDbId = dto.TargetDbId,
            TopicId = dto.TopicId,
            SqlQueryId = dto.SqlQueryId,
            TaskName = dto.TaskName,
            TaskText = dto.TaskText,
            DifficultyLevel = dto.DifficultyLevel
        };
    }

    /// <summary>
    /// Конвертирует Request из API в команду создания для Application-слоя.
    /// </summary>
    public static CreateSqlTaskCommand ToCreateCommand(this CreateSqlTaskRequest request)
    {
        return new CreateSqlTaskCommand(
            TargetDbId: request.TargetDbId,
            TopicId: request.TopicId,
            ReferenceQueryId: request.SqlQueryId, // Маппим новое название API на старое в команде
            TaskName: request.TaskName,
            TaskText: request.TaskText,
            DifficultyLevel: request.DifficultyLevel
        );
    }

    /// <summary>
    /// Конвертирует Request из API в команду обновления для Application-слоя.
    /// </summary>
    public static UpdateSqlTaskCommand ToUpdateCommand(this UpdateSqlTaskRequest request, string id)
    {
        return new UpdateSqlTaskCommand(
            Id: id,
            TaskName: request.TaskName,
            TaskText: request.TaskText,
            DifficultyLevel: request.DifficultyLevel
        );
    }
}
