using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlTraining.Application.Common;
using SqlTraining.Application.Features.Tasks.Interface;
using SqlTraining.Contracts;
using SqlTraining.Contracts.SqlTask;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Web.SqlTask;

/// <summary>
/// Контроллер для управления заданиями SQL-тренажера.
/// </summary>
[ApiController]
[TypeFilter(typeof(ExceptionMappingFilter))]
public sealed class SqlTaskController : ControllerBase
{
    private readonly ISqlTaskService service;

    /// <summary>
    /// Инициализирует контроллер заданий.
    /// </summary>
    public SqlTaskController(ISqlTaskService service)
    {
        this.service = service;
    }

    /// <summary>
    /// Получение списка всех заданий с пагинацией.
    /// </summary>
    [HttpGet(ApiRoutes.SqlTasks.Tasks)]
    [ProducesResponseType<PageResponse<SqlTaskResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<PageResponse<SqlTaskResponse>> GetAll(
        [FromQuery] int offset,
        [FromQuery] int limit,
        CancellationToken cancellationToken)
    {
        var pagination = Pagination.Create(offset, limit);

        var page = await service.GetAllAsync(pagination, cancellationToken);

        var response = new PageResponse<SqlTaskResponse>
        {
            Items = page.Items.Select(dto => dto.ToResponse()).ToList(),
            Count = page.TotalCount
        };

        return response;
    }

    /// <summary>
    /// Получение задания по его идентификатору.
    /// </summary>
    [HttpGet(ApiRoutes.SqlTasks.Task)]
    [ProducesResponseType<SqlTaskResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = SqlTaskId.Parse(id);

        var dto = await service.GetByIdAsync(entityId, cancellationToken);
        return Ok(dto.ToResponse());
    }

    /// <summary>
    /// Создание нового задания SQL-тренажера.
    /// </summary>
    [HttpPost(ApiRoutes.SqlTasks.Tasks)]
    [ProducesResponseType<SqlTaskResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateSqlTaskRequest request, CancellationToken cancellationToken)
    {
        var command = request.ToCreateCommand();

        var createdDto = await service.CreateAsync(command, cancellationToken);
        var response = createdDto.ToResponse();

        return Created(ApiRoutes.SqlTasks.ForTask(createdDto.Id), response);
    }

    /// <summary>
    /// Обновление параметров существующего задания.
    /// </summary>
    [HttpPut(ApiRoutes.SqlTasks.Task)]
    [ProducesResponseType<SqlTaskResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromRoute] string id,
        [FromBody] UpdateSqlTaskRequest request,
        CancellationToken cancellationToken)
    {
        var command = request.ToUpdateCommand(id);

        await service.UpdateAsync(command, cancellationToken);

        var entityId = SqlTaskId.Parse(id);
        var updatedDto = await service.GetByIdAsync(entityId, cancellationToken);

        return Ok(updatedDto.ToResponse());
    }

    /// <summary>
    /// Удаление задания.
    /// </summary>
    [HttpDelete(ApiRoutes.SqlTasks.Task)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = SqlTaskId.Parse(id);

        await service.DeleteAsync(entityId, cancellationToken);
        return NoContent();
    }
}
