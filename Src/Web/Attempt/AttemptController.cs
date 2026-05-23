using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlTraining.Application.Common;
using SqlTraining.Application.Features.Queries.Interfaces;
using SqlTraining.Contracts;
using SqlTraining.Contracts.Attempt;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Web.Attempt;

/// <summary>
/// Контроллер для управления попытками выполнения заданий.
/// </summary>
[ApiController]
[TypeFilter(typeof(ExceptionMappingFilter))]
public sealed class AttemptController : ControllerBase
{
    private readonly IAttemptService attemptService;

    /// <summary>
    /// Конструктор контроллера.
    /// </summary>
    public AttemptController(IAttemptService attemptService)
    {
        this.attemptService = attemptService;
    }

    /// <summary>
    /// Получение списка всех попыток с пагинацией.
    /// </summary>
    [HttpGet(ApiRoutes.Attempts.AttemptObjects)]
    [ProducesResponseType<PageResponse<AttemptResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<PageResponse<AttemptResponse>> GetAll(
        [FromQuery] int offset,
        [FromQuery] int limit,
        CancellationToken cancellationToken)
    {
        var pagination = Pagination.Create(offset, limit);

        var page = await attemptService.GetAllAsync(pagination, cancellationToken);

        var response = new PageResponse<AttemptResponse>
        {
            Items = page.Items
                .Select(dto => dto.ToResponse())
                .ToList(),
            Count = page.TotalCount
        };

        return response;
    }

    /// <summary>
    /// Получение данных о попытке по её идентификатору.
    /// </summary>
    [HttpGet(ApiRoutes.Attempts.AttemptObject)]
    [ProducesResponseType<AttemptResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute] string id, CancellationToken cancellationToken)
    {
        var attemptId = AttemptId.Parse(id);

        var dto = await attemptService.GetByIdAsync(attemptId, cancellationToken);
        return Ok(dto.ToResponse());
    }

    /// <summary>
    /// Создание новой записи о попытке.
    /// </summary>
    [HttpPost(ApiRoutes.Attempts.AttemptObjects)]
    [ProducesResponseType<AttemptResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateAttemptRequest request, CancellationToken cancellationToken)
    {
        var command = request.ToCreateCommand();

        var createdDto = await attemptService.CreateAsync(command, cancellationToken);
        var response = createdDto.ToResponse();

        return Created(ApiRoutes.Attempts.ForAttempt(createdDto.Id), response);
    }

    /// <summary>
    /// Изменение данных существующей попытки (статус и время завершения).
    /// </summary>
    [HttpPut(ApiRoutes.Attempts.AttemptObject)]
    [ProducesResponseType<AttemptResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromRoute] string id,
        [FromBody] UpdateAttemptRequest request,
        CancellationToken cancellationToken)
    {
        var command = request.ToUpdateCommand(id);

        await attemptService.UpdateAsync(command, cancellationToken);

        var attemptId = AttemptId.Parse(id);
        var updatedDto = await attemptService.GetByIdAsync(attemptId, cancellationToken);

        return Ok(updatedDto.ToResponse());
    }

    /// <summary>
    /// Удаление записи о попытке.
    /// </summary>
    [HttpDelete(ApiRoutes.Attempts.AttemptObject)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] string id, CancellationToken cancellationToken)
    {
        var attemptId = AttemptId.Parse(id);

        await attemptService.DeleteAsync(attemptId, cancellationToken);
        return NoContent();
    }
}
