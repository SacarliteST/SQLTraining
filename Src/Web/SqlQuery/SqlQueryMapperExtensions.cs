using SqlTraining.Application.Features.Queries.Commands;
using SqlTraining.Application.Features.Queries.DTOs;
using SqlTraining.Contracts.SqlQuery;

namespace SqlTraining.Web.SqlQuery;

/// <summary>
/// Методы расширения для маппинга контрактов эталонных SQL-запросов.
/// </summary>
internal static class SqlQueryMapperExtensions
{
    /// <summary>
    /// Конвертирует DTO из Application-слоя в Response для API.
    /// </summary>
    public static SqlQueryResponse ToResponse(this SqlQueryDto dto)
    {
        return new SqlQueryResponse
        {
            Id = dto.Id,
            QueryText = dto.QueryText,
            StrictColumnOrder = dto.StrictColumnOrder,
            StrictRowOrder = dto.StrictRowOrder
        };
    }

    /// <summary>
    /// Конвертирует Request из API в команду создания для Application-слоя.
    /// </summary>
    public static CreateSqlQueryCommand ToCreateCommand(this CreateSqlQueryRequest request)
    {
        return new CreateSqlQueryCommand(
            QueryText: request.QueryText,
            StrictColumnOrder: request.StrictColumnOrder,
            StrictRowOrder: request.StrictRowOrder);
    }

    /// <summary>
    /// Конвертирует Request из API в команду обновления для Application-слоя.
    /// </summary>
    public static UpdateSqlQueryCommand ToUpdateCommand(this UpdateSqlQueryRequest request, string id)
    {
        return new UpdateSqlQueryCommand(
            Id: id,
            QueryText: request.QueryText,
            StrictColumnOrder: request.StrictColumnOrder,
            StrictRowOrder: request.StrictRowOrder);
    }
}
