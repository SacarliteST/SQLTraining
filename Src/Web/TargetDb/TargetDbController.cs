using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlTraining.Application.Common;
using SqlTraining.Application.Features.Tasks.Interface;
using SqlTraining.Contracts;
using SqlTraining.Contracts.TargetDb;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Web.TargetDb;

/// <summary>
/// Контроллер для управления целевыми базами данных (песочницами).
/// </summary>
[ApiController]
[TypeFilter(typeof(ExceptionMappingFilter))]
public sealed class TargetDbController : ControllerBase
{
    private readonly ITargetDbService service;

    /// <summary>
    /// Инициализирует контроллер песочниц.
    /// </summary>
    public TargetDbController(ITargetDbService service)
    {
        this.service = service;
    }

    /// <summary>
    /// Получение списка всех целевых баз данных с пагинацией.
    /// </summary>
    [HttpGet(ApiRoutes.TargetDbs.TargetDbObjects)]
    [ProducesResponseType<PageResponse<TargetDbResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<PageResponse<TargetDbResponse>> GetAll(
        [FromQuery] int offset,
        [FromQuery] int limit,
        CancellationToken cancellationToken)
    {
        var pagination = Pagination.Create(offset, limit);

        var page = await service.GetAllAsync(pagination, cancellationToken);

        var response = new PageResponse<TargetDbResponse>
        {
            Items = page.Items.Select(dto => dto.ToResponse()).ToList(),
            Count = page.TotalCount
        };

        return response;
    }

    /// <summary>
    /// Получение целевой базы данных по её идентификатору.
    /// </summary>
    [HttpGet(ApiRoutes.TargetDbs.TargetDbObject)]
    [ProducesResponseType<TargetDbResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = TargetDbId.Parse(id);

        var dto = await service.GetByIdAsync(entityId, cancellationToken);
        return Ok(dto.ToResponse());
    }

    /// <summary>
    /// Регистрация новой целевой базы данных.
    /// </summary>
    [HttpPost(ApiRoutes.TargetDbs.TargetDbObjects)]
    [ProducesResponseType<TargetDbResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateTargetDbRequest request, CancellationToken cancellationToken)
    {
        var command = request.ToCreateCommand();

        var createdDto = await service.CreateAsync(command, cancellationToken);
        var response = createdDto.ToResponse();

        return Created(ApiRoutes.TargetDbs.ForTargetDb(createdDto.Id), response);
    }

    /// <summary>
    /// Изменение параметров существующей песочницы.
    /// </summary>
    [HttpPut(ApiRoutes.TargetDbs.TargetDbObject)]
    [ProducesResponseType<TargetDbResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromRoute] string id,
        [FromBody] UpdateTargetDbRequest request,
        CancellationToken cancellationToken)
    {
        var command = request.ToUpdateCommand(id);

        await service.UpdateAsync(command, cancellationToken);

        var entityId = TargetDbId.Parse(id);
        var updatedDto = await service.GetByIdAsync(entityId, cancellationToken);

        return Ok(updatedDto.ToResponse());
    }

    /// <summary>
    /// Удаление песочницы из системы.
    /// </summary>
    [HttpDelete(ApiRoutes.TargetDbs.TargetDbObject)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = TargetDbId.Parse(id);

        await service.DeleteAsync(entityId, cancellationToken);
        return NoContent();
    }
}
