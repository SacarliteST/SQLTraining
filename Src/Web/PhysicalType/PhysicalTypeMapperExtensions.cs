using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Contracts.PhysicalType;

namespace SqlTraining.Web.PhysicalType;

/// <summary>
/// Методы расширения для маппинга контрактов физических типов данных.
/// </summary>
internal static class PhysicalTypeMapperExtensions
{
    /// <summary>
    /// Конвертирует DTO из Application-слоя в Response для API.
    /// </summary>
    public static PhysicalTypeResponse ToResponse(this PhysicalTypeDto dto)
    {
        return new PhysicalTypeResponse
        {
            Id = dto.Id,
            DbmsId = dto.DbmsId,
            TypeName = dto.TypeName
        };
    }

    /// <summary>
    /// Конвертирует Request из API в команду создания для Application-слоя.
    /// </summary>
    public static CreatePhysicalTypeCommand ToCreateCommand(this CreatePhysicalTypeRequest request)
    {
        return new CreatePhysicalTypeCommand(
            DbmsId: request.DbmsId,
            TypeName: request.TypeName);
    }

    /// <summary>
    /// Конвертирует Request из API в команду обновления для Application-слоя.
    /// </summary>
    public static UpdatePhysicalTypeCommand ToUpdateCommand(this UpdatePhysicalTypeRequest request, string id)
    {
        return new UpdatePhysicalTypeCommand(
            Id: id,
            TypeName: request.TypeName);
    }
}
