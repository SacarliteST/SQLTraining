using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlTraining.Application.Common;
using SqlTraining.Application.Features.DataBaseSpecification.Interfaces;
using SqlTraining.Contracts;
using SqlTraining.Contracts.PhysicalType;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Web.PhysicalType;

/// <summary>
/// Контроллер для управления физическими типами данных СУБД.
/// </summary>
[ApiController]
[TypeFilter(typeof(ExceptionMappingFilter))]
public sealed class PhysicalTypeController : ControllerBase
{
    private readonly IPhysicalTypeService service;

    /// <summary>
    /// Инициализирует контроллер физических типов.
    /// </summary>
    public PhysicalTypeController(IPhysicalTypeService service)
    {
        this.service = service;
    }

    /// <summary>
    /// Получение списка всех физических типов с пагинацией.
    /// </summary>
    [HttpGet(ApiRoutes.PhysicalTypes.Types)]
    [ProducesResponseType<PageResponse<PhysicalTypeResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<PageResponse<PhysicalTypeResponse>> GetAll(
        [FromQuery] int offset,
        [FromQuery] int limit,
        CancellationToken cancellationToken)
    {
        var pagination = Pagination.Create(offset, limit);

        var page = await service.GetAllAsync(pagination, cancellationToken);

        var response = new PageResponse<PhysicalTypeResponse>
        {
            Items = page.Items.Select(dto => dto.ToResponse()).ToList(),
            Count = page.TotalCount
        };

        return response;
    }

    /// <summary>
    /// Получение физического типа по его идентификатору.
    /// </summary>
    [HttpGet(ApiRoutes.PhysicalTypes.Type)]
    [ProducesResponseType<PhysicalTypeResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = PhysicalTypeId.Parse(id);

        var dto = await service.GetByIdAsync(entityId, cancellationToken);
        return Ok(dto.ToResponse());
    }

    /// <summary>
    /// Регистрация нового физического типа данных для СУБД.
    /// </summary>
    [HttpPost(ApiRoutes.PhysicalTypes.Types)]
    [ProducesResponseType<PhysicalTypeResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreatePhysicalTypeRequest request, CancellationToken cancellationToken)
    {
        var command = request.ToCreateCommand();

        var createdDto = await service.CreateAsync(command, cancellationToken);
        var response = createdDto.ToResponse();

        return Created(ApiRoutes.PhysicalTypes.ForType(createdDto.Id), response);
    }

    /// <summary>
    /// Изменение существующего физического типа данных.
    /// </summary>
    [HttpPut(ApiRoutes.PhysicalTypes.Type)]
    [ProducesResponseType<PhysicalTypeResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromRoute] string id,
        [FromBody] UpdatePhysicalTypeRequest request,
        CancellationToken cancellationToken)
    {
        var command = request.ToUpdateCommand(id);

        await service.UpdateAsync(command, cancellationToken);

        var entityId = PhysicalTypeId.Parse(id);
        var updatedDto = await service.GetByIdAsync(entityId, cancellationToken);

        return Ok(updatedDto.ToResponse());
    }

    /// <summary>
    /// Удаление физического типа данных.
    /// </summary>
    [HttpDelete(ApiRoutes.PhysicalTypes.Type)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = PhysicalTypeId.Parse(id);

        await service.DeleteAsync(entityId, cancellationToken);
        return NoContent();
    }
}
