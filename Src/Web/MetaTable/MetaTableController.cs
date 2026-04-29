using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlTraining.Application.Common;
using SqlTraining.Application.Features.DataBaseSpecification.Interfaces;
using SqlTraining.Contracts;
using SqlTraining.Contracts.MetaTable;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Web.MetaTable;

/// <summary>
/// Контроллер для управления мета-описаниями таблиц.
/// </summary>
[ApiController]
[TypeFilter(typeof(ExceptionMappingFilter))]
public sealed class MetaTableController : ControllerBase
{
    private readonly IMetaTableService service;

    /// <summary>
    /// Инициализирует контроллер мета-таблиц.
    /// </summary>
    public MetaTableController(IMetaTableService service)
    {
        this.service = service;
    }

    /// <summary>
    /// Получение списка всех мета-таблиц с пагинацией.
    /// </summary>
    [HttpGet(ApiRoutes.MetaTables.Tables)]
    [ProducesResponseType<PageResponse<MetaTableResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<PageResponse<MetaTableResponse>> GetAll(
        [FromQuery] int offset,
        [FromQuery] int limit,
        CancellationToken cancellationToken)
    {
        var pagination = Pagination.Create(offset, limit);

        var page = await service.GetAllAsync(pagination, cancellationToken);

        var response = new PageResponse<MetaTableResponse>
        {
            Items = page.Items.Select(dto => dto.ToResponse()).ToList(),
            Count = page.TotalCount
        };

        return response;
    }

    /// <summary>
    /// Получение мета-таблицы по её идентификатору.
    /// </summary>
    [HttpGet(ApiRoutes.MetaTables.Table)]
    [ProducesResponseType<MetaTableResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = MetaTableId.Parse(id);

        var dto = await service.GetByIdAsync(entityId, cancellationToken);
        return Ok(dto.ToResponse());
    }

    /// <summary>
    /// Создание новой мета-таблицы.
    /// </summary>
    [HttpPost(ApiRoutes.MetaTables.Tables)]
    [ProducesResponseType<MetaTableResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateMetaTableRequest request, CancellationToken cancellationToken)
    {
        var command = request.ToCreateCommand();

        var createdDto = await service.CreateAsync(command, cancellationToken);
        var response = createdDto.ToResponse();

        return Created(ApiRoutes.MetaTables.ForTable(createdDto.Id), response);
    }

    /// <summary>
    /// Обновление параметров существующей мета-таблицы.
    /// </summary>
    [HttpPut(ApiRoutes.MetaTables.Table)]
    [ProducesResponseType<MetaTableResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromRoute] string id,
        [FromBody] UpdateMetaTableRequest request,
        CancellationToken cancellationToken)
    {
        var command = request.ToUpdateCommand(id);

        await service.UpdateAsync(command, cancellationToken);

        var entityId = MetaTableId.Parse(id);
        var updatedDto = await service.GetByIdAsync(entityId, cancellationToken);

        return Ok(updatedDto.ToResponse());
    }

    /// <summary>
    /// Удаление мета-таблицы.
    /// </summary>
    [HttpDelete(ApiRoutes.MetaTables.Table)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = MetaTableId.Parse(id);

        await service.DeleteAsync(entityId, cancellationToken);
        return NoContent();
    }
}
