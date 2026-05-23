using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Contracts.MetaAttribute;

namespace SqlTraining.Web.MetaAttribute;

/// <summary>
/// Методы расширения для маппинга контрактов мета-атрибутов.
/// </summary>
internal static class MetaAttributeMapperExtensions
{
    /// <summary>
    /// Конвертирует DTO из Application-слоя в Response для API.
    /// </summary>
    public static MetaAttributeResponse ToResponse(this MetaAttributeDto dto)
    {
        return new MetaAttributeResponse
        {
            Id = dto.Id,
            MetaTableId = dto.MetaTableId,
            AbstractTypeId = dto.AbstractTypeId,
            AttributeName = dto.AttributeName,
            IsPrimaryKey = dto.IsPrimaryKey,
            IsRequired = dto.IsRequired,
            SortOrder = dto.SortOrder
        };
    }

    /// <summary>
    /// Конвертирует Request из API в команду создания для Application-слоя.
    /// </summary>
    public static CreateMetaAttributeCommand ToCreateCommand(this CreateMetaAttributeRequest request)
    {
        return new CreateMetaAttributeCommand(
            MetaTableId: request.MetaTableId,
            PhysicalTypeId: request.AbstractTypeId,
            AttributeName: request.AttributeName,
            IsPrimaryKey: request.IsPrimaryKey,
            IsRequired: request.IsRequired,
            SortOrder: request.SortOrder);
    }

    /// <summary>
    /// Конвертирует Request из API в команду обновления для Application-слоя.
    /// </summary>
    public static UpdateMetaAttributeCommand ToUpdateCommand(this UpdateMetaAttributeRequest request, string id)
    {
        return new UpdateMetaAttributeCommand(
            Id: id,
            AttributeName: request.AttributeName,
            IsPrimaryKey: request.IsPrimaryKey,
            IsRequired: request.IsRequired,
            SortOrder: request.SortOrder);
    }
}
