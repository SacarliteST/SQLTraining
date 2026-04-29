using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlTraining.Application.Common;
using SqlTraining.Application.Features.DataBaseSpecification.Interfaces;
using SqlTraining.Contracts;
using SqlTraining.Contracts.AbstractType;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Web.AbstractType;

/// <summary>
/// Контроллер для управления абстрактными типами данных.
/// </summary>
[ApiController]
[TypeFilter(typeof(ExceptionMappingFilter))]
public sealed class AbstractTypeController : ControllerBase
{
    private readonly IAbstractTypeService abstractTypeService;

    /// <summary>
    /// Конструктор.
    /// </summary>
    public AbstractTypeController(IAbstractTypeService abstractTypeService)
    {
        this.abstractTypeService = abstractTypeService;
    }

    /// <summary>
    /// Получение всех абстрактных типов с пагинацией.
    /// </summary>
    [HttpGet(ApiRoutes.AbstractTypes.AbstractTypeObjects)]
    [ProducesResponseType<PageResponse<AbstractTypeResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<PageResponse<AbstractTypeResponse>> GetAll(
        [FromQuery] int offset,
        [FromQuery] int limit,
        CancellationToken cancellationToken)
    {
        var pagination = Pagination.Create(offset, limit);

        var page = await abstractTypeService.GetAllAsync(pagination, cancellationToken);

        var response = new PageResponse<AbstractTypeResponse>
        {
            Items = page.Items
                .Select(dto => dto.ToResponse())
                .ToList(),
            Count = page.TotalCount
        };

        return response;
    }

    /// <summary>
    /// Получение абстрактного типа по Id.
    /// </summary>
    [HttpGet(ApiRoutes.AbstractTypes.AbstractTypeObject)]
    [ProducesResponseType<AbstractTypeResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute] string id, CancellationToken cancellationToken)
    {
        var abstractTypeId = AbstractTypeId.Parse(id);

        var dto = await abstractTypeService.GetByIdAsync(abstractTypeId, cancellationToken);
        return Ok(dto.ToResponse());
    }

    /// <summary>
    /// Создание абстрактного типа данных.
    /// </summary>
    [HttpPost(ApiRoutes.AbstractTypes.AbstractTypeObjects)]
    [ProducesResponseType<AbstractTypeResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateOrUpdateAbstractTypeRequest request, CancellationToken cancellationToken)
    {
        var command = request.ToCreateCommand();

        var createdDto = await abstractTypeService.CreateAsync(command, cancellationToken);
        var response = createdDto.ToResponse();

        return Created(ApiRoutes.AbstractTypes.ForAbstractType(createdDto.Id), response);
    }

    /// <summary>
    /// Изменение существующего абстрактного типа данных.
    /// </summary>
    [HttpPut(ApiRoutes.AbstractTypes.AbstractTypeObject)]
    [ProducesResponseType<AbstractTypeResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromRoute] string id,
        [FromBody] CreateOrUpdateAbstractTypeRequest request,
        CancellationToken cancellationToken)
    {
        var command = request.ToUpdateCommand(id);

        var updatedDto = await abstractTypeService.UpdateAsync(command, cancellationToken);
        return Ok(updatedDto.ToResponse());
    }

    /// <summary>
    /// Удаление абстрактного типа данных.
    /// </summary>
    [HttpDelete(ApiRoutes.AbstractTypes.AbstractTypeObject)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] string id, CancellationToken cancellationToken)
    {
        var abstractTypeId = AbstractTypeId.Parse(id);

        await abstractTypeService.DeleteAsync(abstractTypeId, cancellationToken);
        return NoContent();
    }
}
