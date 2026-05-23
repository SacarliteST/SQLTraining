using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Contracts.AttributeParameterValue;

namespace SqlTraining.Web.AttributeParameterValue;

/// <summary>
/// Методы расширения для маппинга контрактов значений параметров атрибутов.
/// </summary>
internal static class AttributeParameterValueMapperExtensions
{
    /// <summary>
    /// Конвертирует DTO из Application-слоя в Response для API.
    /// </summary>
    public static AttributeParameterValueResponse ToResponse(this AttributeParameterValueDto dto)
    {
        return new AttributeParameterValueResponse
        {
            Id = dto.Id,
            MetaAttributeId = dto.MetaAttributeId,
            ParameterDefinitionId = dto.ParameterDefinitionId,
            ParameterValue = dto.ParameterValue
        };
    }

    /// <summary>
    /// Конвертирует Request из API в команду создания для Application-слоя.
    /// </summary>
    public static CreateAttributeParameterValueCommand ToCreateCommand(this CreateAttributeParameterValueRequest request)
    {
        return new CreateAttributeParameterValueCommand(
            MetaAttributeId: request.MetaAttributeId,
            ParameterDefinitionId: request.ParameterDefinitionId,
            ParameterValue: request.ParameterValue);
    }

    /// <summary>
    /// Конвертирует Request из API в команду обновления для Application-слоя.
    /// </summary>
    public static UpdateAttributeParameterValueCommand ToUpdateCommand(this UpdateAttributeParameterValueRequest request, string id)
    {
        return new UpdateAttributeParameterValueCommand(
            Id: id,
            ParameterValue: request.ParameterValue);
    }
}
