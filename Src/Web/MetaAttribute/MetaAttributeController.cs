using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlTraining.Application.Common;
using SqlTraining.Application.Features.DataBaseSpecification.Interfaces;
using SqlTraining.Contracts;
using SqlTraining.Contracts.MetaAttribute;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Web.MetaAttribute;

/// <summary>
/// Контроллер для управления мета-атрибутами (колонками) таблиц.
/// </summary>
[ApiController]
[TypeFilter(typeof(ExceptionMappingFilter))]
public sealed class MetaAttributeController : ControllerBase
{
    private readonly IMetaAttributeService service;

    /// <summary>
    /// Инициализирует контроллер мета-атрибутов.
    /// </summary>
    public MetaAttributeController(IMetaAttributeService service)
    {
        this.service = service;
    }

    /// <summary>
    /// Получение списка всех мета-атрибутов с пагинацией.
    /// </summary>
    [HttpGet(ApiRoutes.MetaAttributes.Attributes)]
    [ProducesResponseType<PageResponse<MetaAttributeResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<PageResponse<MetaAttributeResponse>> GetAll(
        [FromQuery] int offset,
        [FromQuery] int limit,
        CancellationToken cancellationToken)
    {
        var pagination = Pagination.Create(offset, limit);

        var page = await service.GetAllAsync(pagination, cancellationToken);

        var response = new PageResponse<MetaAttributeResponse>
        {
            Items = page.Items.Select(dto => dto.ToResponse()).ToList(),
            Count = page.TotalCount
        };

        return response;
    }

    /// <summary>
    /// Получение мета-атрибута по его идентификатору.
    /// </summary>
    [HttpGet(ApiRoutes.MetaAttributes.Attribute)]
    [ProducesResponseType<MetaAttributeResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = MetaAttributeId.Parse(id);

        var dto = await service.GetByIdAsync(entityId, cancellationToken);
        return Ok(dto.ToResponse());
    }

    /// <summary>
    /// Создание нового мета-атрибута (колонки).
    /// </summary>
    [HttpPost(ApiRoutes.MetaAttributes.Attributes)]
    [ProducesResponseType<MetaAttributeResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateMetaAttributeRequest request, CancellationToken cancellationToken)
    {
        var command = request.ToCreateCommand();

        var createdDto = await service.CreateAsync(command, cancellationToken);
        var response = createdDto.ToResponse();

        return Created(ApiRoutes.MetaAttributes.ForAttribute(createdDto.Id), response);
    }

    /// <summary>
    /// Обновление существующего мета-атрибута.
    /// </summary>
    [HttpPut(ApiRoutes.MetaAttributes.Attribute)]
    [ProducesResponseType<MetaAttributeResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromRoute] string id,
        [FromBody] UpdateMetaAttributeRequest request,
        CancellationToken cancellationToken)
    {
        var command = request.ToUpdateCommand(id);

        await service.UpdateAsync(command, cancellationToken);

        var entityId = MetaAttributeId.Parse(id);
        var updatedDto = await service.GetByIdAsync(entityId, cancellationToken);

        return Ok(updatedDto.ToResponse());
    }

    /// <summary>
    /// Удаление мета-атрибута.
    /// </summary>
    [HttpDelete(ApiRoutes.MetaAttributes.Attribute)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = MetaAttributeId.Parse(id);

        await service.DeleteAsync(entityId, cancellationToken);
        return NoContent();
    }
}
