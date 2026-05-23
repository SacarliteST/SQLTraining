using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlTraining.Application.Common;
using SqlTraining.Application.Features.DataBaseSpecification.Interfaces;
using SqlTraining.Contracts;
using SqlTraining.Contracts.DataRecord;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Web.DataRecord;

/// <summary>
/// Контроллер для управления строками данных (якорями EAV).
/// </summary>
[ApiController]
[TypeFilter(typeof(ExceptionMappingFilter))]
public sealed class DataRecordController : ControllerBase
{
    private readonly IDataRecordService service;

    /// <summary>
    /// Инициализирует контроллер строк данных.
    /// </summary>
    public DataRecordController(IDataRecordService service)
    {
        this.service = service;
    }

    /// <summary>
    /// Получение списка всех строк данных с пагинацией.
    /// </summary>
    [HttpGet(ApiRoutes.DataRecords.Records)]
    [ProducesResponseType<PageResponse<DataRecordResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<PageResponse<DataRecordResponse>> GetAll(
        [FromQuery] int offset,
        [FromQuery] int limit,
        CancellationToken cancellationToken)
    {
        var pagination = Pagination.Create(offset, limit);

        var page = await service.GetAllAsync(pagination, cancellationToken);

        var response = new PageResponse<DataRecordResponse>
        {
            Items = page.Items.Select(dto => dto.ToResponse()).ToList(),
            Count = page.TotalCount
        };

        return response;
    }

    /// <summary>
    /// Получение строки данных по её идентификатору.
    /// </summary>
    [HttpGet(ApiRoutes.DataRecords.Record)]
    [ProducesResponseType<DataRecordResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = DataRecordId.Parse(id);

        var dto = await service.GetByIdAsync(entityId, cancellationToken);
        return Ok(dto.ToResponse());
    }

    /// <summary>
    /// Создание новой строки данных.
    /// </summary>
    [HttpPost(ApiRoutes.DataRecords.Records)]
    [ProducesResponseType<DataRecordResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateDataRecordRequest request, CancellationToken cancellationToken)
    {
        var command = request.ToCreateCommand();

        var createdDto = await service.CreateAsync(command, cancellationToken);
        var response = createdDto.ToResponse();

        return Created(ApiRoutes.DataRecords.ForRecord(createdDto.Id), response);
    }

    /// <summary>
    /// Обновление существующей строки данных.
    /// </summary>
    [HttpPut(ApiRoutes.DataRecords.Record)]
    [ProducesResponseType<DataRecordResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromRoute] string id,
        [FromBody] UpdateDataRecordRequest request,
        CancellationToken cancellationToken)
    {
        var command = request.ToUpdateCommand(id);

        await service.UpdateAsync(command, cancellationToken);

        var entityId = DataRecordId.Parse(id);
        var updatedDto = await service.GetByIdAsync(entityId, cancellationToken);

        return Ok(updatedDto.ToResponse());
    }

    /// <summary>
    /// Удаление строки данных.
    /// </summary>
    [HttpDelete(ApiRoutes.DataRecords.Record)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = DataRecordId.Parse(id);

        await service.DeleteAsync(entityId, cancellationToken);
        return NoContent();
    }
}
