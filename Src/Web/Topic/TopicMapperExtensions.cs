using SqlTraining.Application.Features.Tasks.Commands;
using SqlTraining.Application.Features.Tasks.DTOs;
using SqlTraining.Contracts.Topic;

namespace SqlTraining.Web.Topic;

/// <summary>
/// Методы расширения для маппинга контрактов тематических разделов.
/// </summary>
internal static class TopicMapperExtensions
{
    /// <summary>
    /// Конвертирует DTO из Application-слоя в Response для API.
    /// </summary>
    public static TopicResponse ToResponse(this TopicDto dto)
    {
        return new TopicResponse
        {
            Id = dto.Id,
            TopicName = dto.TopicName,
            ParentTopicId = dto.ParentTopicId
        };
    }

    /// <summary>
    /// Конвертирует Request из API в команду создания для Application-слоя.
    /// </summary>
    public static CreateTopicCommand ToCreateCommand(this CreateTopicRequest request)
    {
        return new CreateTopicCommand(
            TopicName: request.TopicName,
            ParentTopicId: request.ParentTopicId);
    }

    /// <summary>
    /// Конвертирует Request из API в команду обновления для Application-слоя.
    /// </summary>
    public static UpdateTopicCommand ToUpdateCommand(this UpdateTopicRequest request, string id)
    {
        return new UpdateTopicCommand(
            Id: id,
            TopicName: request.TopicName);
    }
}
