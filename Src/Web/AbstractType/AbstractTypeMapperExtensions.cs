using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Contracts.AbstractType;

namespace SqlTraining.Web.AbstractType;

/// <summary>
/// Методы расширения для маппинга контрактов абстрактных типов.
/// </summary>
internal static class AbstractTypeMapperExtensions
{
    /// <summary>
    /// Конвертирует DTO из Application-слоя в Response для API.
    /// </summary>
    public static AbstractTypeResponse ToResponse(this AbstractTypeDto dto)
    {
        return new AbstractTypeResponse
        {
            Id = dto.Id,
            TypeName = dto.TypeName,
            Description = dto.Description
        };
    }

    /// <summary>
    /// Конвертирует Request из API в команду создания для Application-слоя.
    /// </summary>
    public static CreateAbstractTypeCommand ToCreateCommand(this CreateOrUpdateAbstractTypeRequest request)
    {
        return new CreateAbstractTypeCommand(
            TypeName: request.TypeName,
            Description: request.Description);
    }

    /// <summary>
    /// Конвертирует Request из API в команду обновления для Application-слоя.
    /// </summary>
    public static UpdateAbstractTypeCommand ToUpdateCommand(this CreateOrUpdateAbstractTypeRequest request, string id)
    {
        return new UpdateAbstractTypeCommand(
            Id: id,
            TypeName: request.TypeName,
            Description: request.Description);
    }
}
