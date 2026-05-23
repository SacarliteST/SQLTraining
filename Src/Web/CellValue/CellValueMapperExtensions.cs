using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Contracts.CellValue;

namespace SqlTraining.Web.CellValue;

/// <summary>
/// Методы расширения для маппинга контрактов значений ячеек.
/// </summary>
internal static class CellValueMapperExtensions
{
    /// <summary>
    /// Конвертирует DTO из Application-слоя в Response для API.
    /// </summary>
    public static CellValueResponse ToResponse(this CellValueDto dto)
    {
        return new CellValueResponse
        {
            Id = dto.Id,
            DataRecordId = dto.DataRecordId,
            MetaAttributeId = dto.MetaAttributeId,
            TextValue = dto.TextValue
        };
    }

    /// <summary>
    /// Конвертирует Request из API в команду создания для Application-слоя.
    /// </summary>
    public static CreateCellValueCommand ToCreateCommand(this CreateCellValueRequest request)
    {
        return new CreateCellValueCommand(
            DataRecordId: request.DataRecordId,
            MetaAttributeId: request.MetaAttributeId,
            TextValue: request.TextValue);
    }

    /// <summary>
    /// Конвертирует Request из API в команду обновления для Application-слоя.
    /// </summary>
    public static UpdateCellValueCommand ToUpdateCommand(this UpdateCellValueRequest request, string id)
    {
        return new UpdateCellValueCommand(
            Id: id,
            TextValue: request.TextValue);
    }
}
