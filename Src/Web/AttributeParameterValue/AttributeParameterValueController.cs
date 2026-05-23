using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlTraining.Application.Common;
using SqlTraining.Application.Features.DataBaseSpecification.Interfaces;
using SqlTraining.Contracts;
using SqlTraining.Contracts.AttributeParameterValue;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Web.AttributeParameterValue;

/// <summary>
/// Контроллер для управления значениями параметров атрибутов.
/// </summary>
[ApiController]
[TypeFilter(typeof(ExceptionMappingFilter))]
public sealed class AttributeParameterValueController : ControllerBase
{
    private readonly IAttributeParameterValueService service;

    /// <summary>
    /// Инициализирует контроллер.
    /// </summary>
    public AttributeParameterValueController(IAttributeParameterValueService service)
    {
        this.service = service;
    }

    /// <summary>
    /// Получение списка всех значений параметров с пагинацией.
    /// </summary>
    [HttpGet(ApiRoutes.AttributeParameterValues.Values)]
    [ProducesResponseType<PageResponse<AttributeParameterValueResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<PageResponse<AttributeParameterValueResponse>> GetAll(
        [FromQuery] int offset,
        [FromQuery] int limit,
        CancellationToken cancellationToken)
    {
        var pagination = Pagination.Create(offset, limit);

        var page = await service.GetAllAsync(pagination, cancellationToken);

        var response = new PageResponse<AttributeParameterValueResponse>
        {
            Items = page.Items.Select(dto => dto.ToResponse()).ToList(),
            Count = page.TotalCount
        };

        return response;
    }

    /// <summary>
    /// Получение значения параметра по его идентификатору.
    /// </summary>
    [HttpGet(ApiRoutes.AttributeParameterValues.Value)]
    [ProducesResponseType<AttributeParameterValueResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = AttributeParameterValueId.Parse(id);

        var dto = await service.GetByIdAsync(entityId, cancellationToken);
        return Ok(dto.ToResponse());
    }

    /// <summary>
    /// Создание нового значения параметра для атрибута.
    /// </summary>
    [HttpPost(ApiRoutes.AttributeParameterValues.Values)]
    [ProducesResponseType<AttributeParameterValueResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateAttributeParameterValueRequest request, CancellationToken cancellationToken)
    {
        var command = request.ToCreateCommand();

        var createdDto = await service.CreateAsync(command, cancellationToken);
        var response = createdDto.ToResponse();

        return Created(ApiRoutes.AttributeParameterValues.ForValue(createdDto.Id), response);
    }

    /// <summary>
    /// Изменение существующего значения параметра атрибута.
    /// </summary>
    [HttpPut(ApiRoutes.AttributeParameterValues.Value)]
    [ProducesResponseType<AttributeParameterValueResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromRoute] string id,
        [FromBody] UpdateAttributeParameterValueRequest request,
        CancellationToken cancellationToken)
    {
        var command = request.ToUpdateCommand(id);

        await service.UpdateAsync(command, cancellationToken);

        var entityId = AttributeParameterValueId.Parse(id);
        var updatedDto = await service.GetByIdAsync(entityId, cancellationToken);

        return Ok(updatedDto.ToResponse());
    }

    /// <summary>
    /// Удаление значения параметра атрибута.
    /// </summary>
    [HttpDelete(ApiRoutes.AttributeParameterValues.Value)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = AttributeParameterValueId.Parse(id);

        await service.DeleteAsync(entityId, cancellationToken);
        return NoContent();
    }
}
