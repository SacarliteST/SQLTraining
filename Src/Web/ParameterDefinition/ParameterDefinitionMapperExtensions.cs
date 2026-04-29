using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Contracts.ParameterDefinition;

namespace SqlTraining.Web.ParameterDefinition;

/// <summary>
/// Методы расширения для маппинга контрактов определений параметров.
/// </summary>
internal static class ParameterDefinitionMapperExtensions
{
    /// <summary>
    /// Конвертирует DTO из Application-слоя в Response для API.
    /// </summary>
    public static ParameterDefinitionResponse ToResponse(this ParameterDefinitionDto dto)
    {
        return new ParameterDefinitionResponse
        {
            Id = dto.Id,
            PhysicalTypeId = dto.PhysicalTypeId,
            ParameterKey = dto.ParameterKey,
            DisplayName = dto.DisplayName,
            InputType = dto.InputType,
            DefaultValue = dto.DefaultValue,
            SortOrder = dto.SortOrder,
            SqlFragment = dto.SqlFragment,
            IsRequired = dto.IsRequired,
            ValuePrefix = dto.ValuePrefix,
            ValueSuffix = dto.ValueSuffix,
            Separator = dto.Separator
        };
    }

    /// <summary>
    /// Конвертирует Request из API в команду создания для Application-слоя.
    /// </summary>
    public static CreateParameterDefinitionCommand ToCreateCommand(this CreateParameterDefinitionRequest request)
    {
        return new CreateParameterDefinitionCommand(
            PhysicalTypeId: request.PhysicalTypeId,
            ParameterKey: request.ParameterKey,
            DisplayName: request.DisplayName,
            InputType: request.InputType,
            DefaultValue: request.DefaultValue,
            SortOrder: request.SortOrder,
            SqlFragment: request.SqlFragment,
            IsRequired: request.IsRequired,
            ValuePrefix: request.ValuePrefix,
            ValueSuffix: request.ValueSuffix,
            Separator: request.Separator);
    }

    /// <summary>
    /// Конвертирует Request из API в команду обновления для Application-слоя.
    /// </summary>
    public static UpdateParameterDefinitionCommand ToUpdateCommand(this UpdateParameterDefinitionRequest request, string id)
    {
        return new UpdateParameterDefinitionCommand(
            Id: id,
            ParameterKey: request.ParameterKey,
            DisplayName: request.DisplayName,
            InputType: request.InputType,
            DefaultValue: request.DefaultValue,
            SortOrder: request.SortOrder,
            SqlFragment: request.SqlFragment,
            IsRequired: request.IsRequired,
            ValuePrefix: request.ValuePrefix,
            ValueSuffix: request.ValueSuffix,
            Separator: request.Separator);
    }
}
