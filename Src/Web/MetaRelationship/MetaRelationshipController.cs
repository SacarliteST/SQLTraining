using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlTraining.Application.Common;
using SqlTraining.Application.Features.DataBaseSpecification.Interfaces;
using SqlTraining.Contracts;
using SqlTraining.Contracts.MetaRelationship;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Web.MetaRelationship;

/// <summary>
/// Контроллер для управления связями (внешними ключами) между мета-атрибутами.
/// </summary>
[ApiController]
[TypeFilter(typeof(ExceptionMappingFilter))]
public sealed class MetaRelationshipController : ControllerBase
{
    private readonly IMetaRelationshipService service;

    /// <summary>
    /// Инициализирует контроллер связей.
    /// </summary>
    public MetaRelationshipController(IMetaRelationshipService service)
    {
        this.service = service;
    }

    /// <summary>
    /// Получение списка всех связей с пагинацией.
    /// </summary>
    [HttpGet(ApiRoutes.MetaRelationships.Relationships)]
    [ProducesResponseType<PageResponse<MetaRelationshipResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<PageResponse<MetaRelationshipResponse>> GetAll(
        [FromQuery] int offset,
        [FromQuery] int limit,
        CancellationToken cancellationToken)
    {
        var pagination = Pagination.Create(offset, limit);

        var page = await service.GetAllAsync(pagination, cancellationToken);

        var response = new PageResponse<MetaRelationshipResponse>
        {
            Items = page.Items.Select(dto => dto.ToResponse()).ToList(),
            Count = page.TotalCount
        };

        return response;
    }

    /// <summary>
    /// Получение связи по её идентификатору.
    /// </summary>
    [HttpGet(ApiRoutes.MetaRelationships.Relationship)]
    [ProducesResponseType<MetaRelationshipResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = MetaRelationshipId.Parse(id);

        var dto = await service.GetByIdAsync(entityId, cancellationToken);
        return Ok(dto.ToResponse());
    }

    /// <summary>
    /// Создание новой связи (внешнего ключа).
    /// </summary>
    [HttpPost(ApiRoutes.MetaRelationships.Relationships)]
    [ProducesResponseType<MetaRelationshipResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateMetaRelationshipRequest request, CancellationToken cancellationToken)
    {
        var command = request.ToCreateCommand();

        var createdDto = await service.CreateAsync(command, cancellationToken);
        var response = createdDto.ToResponse();

        return Created(ApiRoutes.MetaRelationships.ForRelationship(createdDto.Id), response);
    }

    /// <summary>
    /// Обновление параметров существующей связи.
    /// </summary>
    [HttpPut(ApiRoutes.MetaRelationships.Relationship)]
    [ProducesResponseType<MetaRelationshipResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromRoute] string id,
        [FromBody] UpdateMetaRelationshipRequest request,
        CancellationToken cancellationToken)
    {
        var command = request.ToUpdateCommand(id);

        await service.UpdateAsync(command, cancellationToken);

        var entityId = MetaRelationshipId.Parse(id);
        var updatedDto = await service.GetByIdAsync(entityId, cancellationToken);

        return Ok(updatedDto.ToResponse());
    }

    /// <summary>
    /// Удаление связи.
    /// </summary>
    [HttpDelete(ApiRoutes.MetaRelationships.Relationship)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = MetaRelationshipId.Parse(id);

        await service.DeleteAsync(entityId, cancellationToken);
        return NoContent();
    }
}
