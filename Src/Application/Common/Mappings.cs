using SqlTraining.Application.Features.Tasks.DTOs;
using SqlTraining.Domain;

namespace SqlTraining.Application.Common;

public static class SqlTaskMappings

{
    /// <summary>
    /// Вспомогательный метод для маппинга сущности в DTO
    /// </summary>
    public static SqlTaskDto ToDto(this SqlTask task)
    {
        return new SqlTaskDto(
            task.Id.ToString(),
            task.TargetDbId.ToString(),
            task.TopicId.ToString(),
            task.SqlQueryId.ToString(),
            task.TaskName,
            task.TaskText,
            task.DifficultyLevel
        );
    }
}
