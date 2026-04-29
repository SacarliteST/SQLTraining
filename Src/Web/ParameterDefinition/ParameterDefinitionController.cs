using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlTraining.Application.Common;
using SqlTraining.Application.Features.DataBaseSpecification.Interfaces;
using SqlTraining.Contracts;
using SqlTraining.Contracts.ParameterDefinition;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Web.ParameterDefinition;

/// <summary>
/// Контроллер для управления определениями параметров физических типов данных.
/// </summary>
[ApiController]
[TypeFilter(typeof(ExceptionMappingFilter))]
public sealed class ParameterDefinitionController : ControllerBase
{
    private readonly IParameterDefinitionService service;

    /// <summary>
    /// Инициализирует контроллер определений параметров.
    /// </summary>
    public ParameterDefinitionController(IParameterDefinitionService service)
    {
        this.service = service;
    }

    /// <summary>
    /// Получение списка всех определений параметров с пагинацией.
    /// </summary>
    [HttpGet(ApiRoutes.ParameterDefinitions.Definitions)]
    [ProducesResponseType<PageResponse<ParameterDefinitionResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<PageResponse<ParameterDefinitionResponse>> GetAll(
        [FromQuery] int offset,
        [FromQuery] int limit,
        CancellationToken cancellationToken)
    {
        var pagination = Pagination.Create(offset, limit);

        var page = await service.GetAllAsync(pagination, cancellationToken);

        var response = new PageResponse<ParameterDefinitionResponse>
        {
            Items = page.Items.Select(dto => dto.ToResponse()).ToList(),
            Count = page.TotalCount
        };

        return response;
    }

    /// <summary>
    /// Получение определения параметра по его идентификатору.
    /// </summary>
    [HttpGet(ApiRoutes.ParameterDefinitions.Definition)]
    [ProducesResponseType<ParameterDefinitionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = ParameterDefinitionId.Parse(id);

        var dto = await service.GetByIdAsync(entityId, cancellationToken);
        return Ok(dto.ToResponse());
    }

    /// <summary>
    /// Создание нового определения параметра.
    /// </summary>
    [HttpPost(ApiRoutes.ParameterDefinitions.Definitions)]
    [ProducesResponseType<ParameterDefinitionResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateParameterDefinitionRequest request, CancellationToken cancellationToken)
    {
        var command = request.ToCreateCommand();

        var createdDto = await service.CreateAsync(command, cancellationToken);
        var response = createdDto.ToResponse();

        return Created(ApiRoutes.ParameterDefinitions.ForDefinition(createdDto.Id), response);
    }

    /// <summary>
    /// Обновление существующего определения параметра.
    /// </summary>
    [HttpPut(ApiRoutes.ParameterDefinitions.Definition)]
    [ProducesResponseType<ParameterDefinitionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromRoute] string id,
        [FromBody] UpdateParameterDefinitionRequest request,
        CancellationToken cancellationToken)
    {
        var command = request.ToUpdateCommand(id);

        await service.UpdateAsync(command, cancellationToken);

        var entityId = ParameterDefinitionId.Parse(id);
        var updatedDto = await service.GetByIdAsync(entityId, cancellationToken);

        return Ok(updatedDto.ToResponse());
    }

    /// <summary>
    /// Удаление определения параметра.
    /// </summary>
    [HttpDelete(ApiRoutes.ParameterDefinitions.Definition)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] string id, CancellationToken cancellationToken)
    {
        var entityId = ParameterDefinitionId.Parse(id);

        await service.DeleteAsync(entityId, cancellationToken);
        return NoContent();
    }
}
