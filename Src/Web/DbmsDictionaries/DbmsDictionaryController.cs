using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlTraining.Application.Common;
using SqlTraining.Application.Features.DataBaseSpecification.Interfaces;
using SqlTraining.Contracts;
using SqlTraining.Contracts.DbmsDictionary;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Web.DbmsDictionaries;

/// <summary>
/// Контроллер для управления справочником поддерживаемых СУБД.
/// </summary>
[ApiController]
[TypeFilter(typeof(ExceptionMappingFilter))]
public sealed class DbmsDictionaryController : ControllerBase
{
    private readonly IDbmsDictionaryService service;

    /// <summary>
    /// Инициализирует контроллер справочника СУБД.
    /// </summary>
    public DbmsDictionaryController(IDbmsDictionaryService service)
    {
        this.service = service;
    }

    /// <summary>
    /// Получение списка всех записей СУБД с пагинацией.
    /// </summary>
    [HttpGet(ApiRoutes.DbmsDictionaries.Dictionaries)]
    [ProducesResponseType<PageResponse<DbmsDictionaryResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<PageResponse<DbmsDictionaryResponse>> GetAll(
        [FromQuery] int offset,
        [FromQuery] int limit,
        CancellationToken cancellationToken)
    {
        var pagination = Pagination.Create(offset, limit);

        var page = await service.GetAllAsync(pagination, cancellationToken);

        var response = new PageResponse<DbmsDictionaryResponse>
        {
            Items = page.Items.Select(dto => dto.ToResponse()).ToList(),
            Count = page.TotalCount
        };

        return response;
    }

    /// <summary>
    /// Получение записи СУБД по её идентификатору.
    /// </summary>
    [HttpGet(ApiRoutes.DbmsDictionaries.Dictionary)]
    [ProducesResponseType<DbmsDictionaryResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = DbmsDictionaryId.Parse(id);

        var dto = await service.GetByIdAsync(entityId, cancellationToken);
        return Ok(dto.ToResponse());
    }

    /// <summary>
    /// Создание новой записи в справочнике СУБД.
    /// </summary>
    [HttpPost(ApiRoutes.DbmsDictionaries.Dictionaries)]
    [ProducesResponseType<DbmsDictionaryResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateDbmsDictionaryRequest request, CancellationToken cancellationToken)
    {
        var command = request.ToCreateCommand();

        var createdDto = await service.CreateAsync(command, cancellationToken);
        var response = createdDto.ToResponse();

        return Created(ApiRoutes.DbmsDictionaries.ForDictionary(createdDto.Id), response);
    }

    /// <summary>
    /// Обновление существующей записи в справочнике СУБД.
    /// </summary>
    [HttpPut(ApiRoutes.DbmsDictionaries.Dictionary)]
    [ProducesResponseType<DbmsDictionaryResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromRoute] string id,
        [FromBody] UpdateDbmsDictionaryRequest request,
        CancellationToken cancellationToken)
    {
        var command = request.ToUpdateCommand(id);

        await service.UpdateAsync(command, cancellationToken);

        var entityId = DbmsDictionaryId.Parse(id);
        var updatedDto = await service.GetByIdAsync(entityId, cancellationToken);

        return Ok(updatedDto.ToResponse());
    }

    /// <summary>
    /// Удаление записи из справочника СУБД.
    /// </summary>
    [HttpDelete(ApiRoutes.DbmsDictionaries.Dictionary)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = DbmsDictionaryId.Parse(id);

        await service.DeleteAsync(entityId, cancellationToken);
        return NoContent();
    }
}
