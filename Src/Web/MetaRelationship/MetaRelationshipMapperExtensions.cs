using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Contracts.MetaRelationship;

namespace SqlTraining.Web.MetaRelationship;

/// <summary>
/// Методы расширения для маппинга контрактов связей мета-атрибутов.
/// </summary>
internal static class MetaRelationshipMapperExtensions
{
    /// <summary>
    /// Конвертирует DTO из Application-слоя в Response для API.
    /// </summary>
    public static MetaRelationshipResponse ToResponse(this MetaRelationshipDto dto)
    {
        return new MetaRelationshipResponse
        {
            Id = dto.Id,
            RelationshipName = dto.RelationshipName,
            SourceAttributeId = dto.SourceAttributeId,
            TargetAttributeId = dto.TargetAttributeId,
            DeleteRule = dto.DeleteRule,
            UpdateRule = dto.UpdateRule
        };
    }

    /// <summary>
    /// Конвертирует Request из API в команду создания для Application-слоя.
    /// </summary>
    public static CreateMetaRelationshipCommand ToCreateCommand(this CreateMetaRelationshipRequest request)
    {
        return new CreateMetaRelationshipCommand(
            RelationshipName: request.RelationshipName,
            SourceAttributeId: request.SourceAttributeId,
            TargetAttributeId: request.TargetAttributeId,
            DeleteRule: request.DeleteRule,
            UpdateRule: request.UpdateRule);
    }

    /// <summary>
    /// Конвертирует Request из API в команду обновления для Application-слоя.
    /// </summary>
    public static UpdateMetaRelationshipCommand ToUpdateCommand(this UpdateMetaRelationshipRequest request, string id)
    {
        return new UpdateMetaRelationshipCommand(
            Id: id,
            RelationshipName: request.RelationshipName,
            DeleteRule: request.DeleteRule,
            UpdateRule: request.UpdateRule);
    }
}
