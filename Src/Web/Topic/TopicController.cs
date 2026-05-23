using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlTraining.Application.Common;
using SqlTraining.Application.Features.Tasks.Interface;
using SqlTraining.Contracts;
using SqlTraining.Contracts.Topic;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Web.Topic;

/// <summary>
/// Контроллер для управления тематическими разделами.
/// </summary>
[ApiController]
[TypeFilter(typeof(ExceptionMappingFilter))]
public sealed class TopicController : ControllerBase
{
    private readonly ITopicService service;

    /// <summary>
    /// Инициализирует контроллер тем.
    /// </summary>
    public TopicController(ITopicService service)
    {
        this.service = service;
    }

    /// <summary>
    /// Получение списка всех тем с пагинацией.
    /// </summary>
    [HttpGet(ApiRoutes.Topics.TopicObjects)]
    [ProducesResponseType<PageResponse<TopicResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<PageResponse<TopicResponse>> GetAll(
        [FromQuery] int offset,
        [FromQuery] int limit,
        CancellationToken cancellationToken)
    {
        var pagination = Pagination.Create(offset, limit);

        var page = await service.GetAllAsync(pagination, cancellationToken);

        var response = new PageResponse<TopicResponse>
        {
            Items = page.Items.Select(dto => dto.ToResponse()).ToList(),
            Count = page.TotalCount
        };

        return response;
    }

    /// <summary>
    /// Получение темы по её идентификатору.
    /// </summary>
    [HttpGet(ApiRoutes.Topics.TopicObject)]
    [ProducesResponseType<TopicResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = TopicId.Parse(id);

        var dto = await service.GetByIdAsync(entityId, cancellationToken);
        return Ok(dto.ToResponse());
    }

    /// <summary>
    /// Создание нового тематического раздела.
    /// </summary>
    [HttpPost(ApiRoutes.Topics.TopicObjects)]
    [ProducesResponseType<TopicResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateTopicRequest request, CancellationToken cancellationToken)
    {
        var command = request.ToCreateCommand();

        var createdDto = await service.CreateAsync(command, cancellationToken);
        var response = createdDto.ToResponse();

        return Created(ApiRoutes.Topics.ForTopic(createdDto.Id), response);
    }

    /// <summary>
    /// Изменение названия существующей темы.
    /// </summary>
    [HttpPut(ApiRoutes.Topics.TopicObject)]
    [ProducesResponseType<TopicResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromRoute] string id,
        [FromBody] UpdateTopicRequest request,
        CancellationToken cancellationToken)
    {
        var command = request.ToUpdateCommand(id);

        await service.UpdateAsync(command, cancellationToken);

        var entityId = TopicId.Parse(id);
        var updatedDto = await service.GetByIdAsync(entityId, cancellationToken);

        return Ok(updatedDto.ToResponse());
    }

    /// <summary>
    /// Удаление тематического раздела.
    /// </summary>
    [HttpDelete(ApiRoutes.Topics.TopicObject)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = TopicId.Parse(id);

        await service.DeleteAsync(entityId, cancellationToken);
        return NoContent();
    }
}
