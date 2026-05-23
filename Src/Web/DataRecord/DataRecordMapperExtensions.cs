using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Contracts.DataRecord;

namespace SqlTraining.Web.DataRecord;

/// <summary>
/// Методы расширения для маппинга контрактов строк данных.
/// </summary>
internal static class DataRecordMapperExtensions
{
    /// <summary>
    /// Конвертирует DTO из Application-слоя в Response для API.
    /// </summary>
    public static DataRecordResponse ToResponse(this DataRecordDto dto)
    {
        return new DataRecordResponse
        {
            Id = dto.Id,
            MetaTableId = dto.MetaTableId,
            SortOrder = dto.SortOrder
        };
    }

    /// <summary>
    /// Конвертирует Request из API в команду создания для Application-слоя.
    /// </summary>
    public static CreateDataRecordCommand ToCreateCommand(this CreateDataRecordRequest request)
    {
        return new CreateDataRecordCommand(
            MetaTableId: request.MetaTableId,
            SortOrder: request.SortOrder);
    }

    /// <summary>
    /// Конвертирует Request из API в команду обновления для Application-слоя.
    /// </summary>
    public static UpdateDataRecordCommand ToUpdateCommand(this UpdateDataRecordRequest request, string id)
    {
        return new UpdateDataRecordCommand(
            Id: id,
            SortOrder: request.SortOrder);
    }
}
