using SqlTraining.Application.Common;
using SqlTraining.Application.Common.Exceptions;
using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Application.Features.DataBaseSpecification.Interfaces;
using SqlTraining.Application.Identity;
using SqlTraining.Application.SqlTrening;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.DataBaseSpecification;
/// <summary>
/// Сервис для управления определениями параметров физических типов данных.
/// </summary>
internal sealed class ParameterDefinitionService
    : BaseCrudService<ParameterDefinition, ParameterDefinitionDto, ParameterDefinitionId, IParameterDefinitionRepository>, IParameterDefinitionService
{
    private readonly ICurrentUserContext userContext;

    /// <summary>
    /// Инициализирует сервис параметра конфигурации для физического типа данных СУБД.
    /// </summary>
    public ParameterDefinitionService(
        IParameterDefinitionRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserContext userContext)
        : base(repository, unitOfWork)
    {
        this.userContext = userContext;
    }

    /// <inheritdoc />
    protected override ParameterDefinitionDto MapToDto(ParameterDefinition entity) =>
        new(
            entity.Id.Value,
            entity.PhysicalTypeId.Value,
            entity.ParameterKey,
            entity.DisplayName,
            entity.InputType,
            entity.DefaultValue,
            entity.SortOrder,
            entity.IsRequired,
            entity.SqlFragment,
            entity.ValuePrefix,
            entity.ValueSuffix,
            entity.Separator
        );

    /// <inheritdoc />
    public async Task<ParameterDefinitionDto> CreateAsync(CreateParameterDefinitionCommand command, CancellationToken ct = default)
    {
        var entity = ParameterDefinition.Create(
            id: null,
            physicalTypeId: PhysicalTypeId.Parse(command.PhysicalTypeId),
            parameterKey: command.ParameterKey,
            displayName: command.DisplayName,
            inputType: command.InputType,
            defaultValue: command.DefaultValue,
            sortOrder: command.SortOrder,
            sqlFragment: command.SqlFragment,
            isRequired: command.IsRequired,
            valuePrefix: command.ValuePrefix,
            valueSuffix: command.ValueSuffix,
            separator: command.Separator,
            creatorId: userContext.GetCurrentUserId());

        await Repository.AddAsync(entity, ct);
        await UnitOfWork.SaveChangesAsync(ct);
        return MapToDto(entity);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(UpdateParameterDefinitionCommand command, CancellationToken ct = default)
    {
        var id = ParameterDefinitionId.Parse(command.Id);
        var entity = await Repository.GetFirstOrDefaultAsync(e => e.Id.Equals(id), ct)
                     ?? throw new EntityNotFoundException($"Параметр {command.Id} не найден.");

        entity.Update(
            command.ParameterKey, command.DisplayName, command.InputType, command.DefaultValue,
            command.SortOrder, command.SqlFragment, command.IsRequired, command.ValuePrefix,
            command.ValueSuffix, command.Separator, userContext.GetCurrentUserId());

        await Repository.UpdateAsync(entity, ct);
        await UnitOfWork.SaveChangesAsync(ct);
    }
}
