using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlTraining.Application.Common;
using SqlTraining.Application.Features.Queries.Interfaces;
using SqlTraining.Contracts;
using SqlTraining.Contracts.SqlQuery;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Web.SqlQuery;

/// <summary>
/// Контроллер для управления эталонными SQL-запросами.
/// </summary>
[ApiController]
[TypeFilter(typeof(ExceptionMappingFilter))]
public sealed class SqlQueryController : ControllerBase
{
    private readonly ISqlQueryService service;

    /// <summary>
    /// Инициализирует контроллер эталонных запросов.
    /// </summary>
    public SqlQueryController(ISqlQueryService service)
    {
        this.service = service;
    }

    /// <summary>
    /// Получение списка всех эталонных запросов с пагинацией.
    /// </summary>
    [HttpGet(ApiRoutes.SqlQueries.Queries)]
    [ProducesResponseType<PageResponse<SqlQueryResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<PageResponse<SqlQueryResponse>> GetAll(
        [FromQuery] int offset,
        [FromQuery] int limit,
        CancellationToken cancellationToken)
    {
        var pagination = Pagination.Create(offset, limit);

        var page = await service.GetAllAsync(pagination, cancellationToken);

        var response = new PageResponse<SqlQueryResponse>
        {
            Items = page.Items.Select(dto => dto.ToResponse()).ToList(),
            Count = page.TotalCount
        };

        return response;
    }

    /// <summary>
    /// Получение эталонного запроса по его идентификатору.
    /// </summary>
    [HttpGet(ApiRoutes.SqlQueries.Query)]
    [ProducesResponseType<SqlQueryResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = SqlQueryId.Parse(id);

        var dto = await service.GetByIdAsync(entityId, cancellationToken);
        return Ok(dto.ToResponse());
    }

    /// <summary>
    /// Создание нового эталонного запроса.
    /// </summary>
    [HttpPost(ApiRoutes.SqlQueries.Queries)]
    [ProducesResponseType<SqlQueryResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateSqlQueryRequest request, CancellationToken cancellationToken)
    {
        var command = request.ToCreateCommand();

        var createdDto = await service.CreateAsync(command, cancellationToken);
        var response = createdDto.ToResponse();

        return Created(ApiRoutes.SqlQueries.ForQuery(createdDto.Id), response);
    }

    /// <summary>
    /// Обновление существующего эталонного запроса.
    /// </summary>
    [HttpPut(ApiRoutes.SqlQueries.Query)]
    [ProducesResponseType<SqlQueryResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromRoute] string id,
        [FromBody] UpdateSqlQueryRequest request,
        CancellationToken cancellationToken)
    {
        var command = request.ToUpdateCommand(id);

        await service.UpdateAsync(command, cancellationToken);

        var entityId = SqlQueryId.Parse(id);
        var updatedDto = await service.GetByIdAsync(entityId, cancellationToken);

        return Ok(updatedDto.ToResponse());
    }

    /// <summary>
    /// Удаление эталонного запроса.
    /// </summary>
    [HttpDelete(ApiRoutes.SqlQueries.Query)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = SqlQueryId.Parse(id);

        await service.DeleteAsync(entityId, cancellationToken);
        return NoContent();
    }
}
