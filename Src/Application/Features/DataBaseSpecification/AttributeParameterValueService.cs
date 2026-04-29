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
/// Сервис для выполнения CRUD-операций над значениями параметров атрибутов.
/// </summary>
public sealed class AttributeParameterValueService :
    BaseCrudService<AttributeParameterValue, AttributeParameterValueDto, AttributeParameterValueId, IAttributeParameterValueRepository>,
    IAttributeParameterValueService
{
    private readonly ICurrentUserContext currentUserContext;

    /// <summary>
    /// Инициализирует новый экземпляр сервиса <see cref="AttributeParameterValueService"/>.
    /// </summary>
    public AttributeParameterValueService(
        IAttributeParameterValueRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserContext currentUserContext)
        : base(repository, unitOfWork)
    {
        this.currentUserContext = currentUserContext;
    }

    /// <inheritdoc />
    public async Task<AttributeParameterValueDto> CreateAsync(CreateAttributeParameterValueCommand command, CancellationToken cancellationToken = default)
    {
        var userId = currentUserContext.GetCurrentUserId();

        var entity = AttributeParameterValue.Create(
            id: null,
            metaAttributeId: MetaAttributeId.Parse(command.MetaAttributeId),
            parameterDefinitionId: ParameterDefinitionId.Parse(command.ParameterDefinitionId),
            parameterValue: command.ParameterValue,
            creatorId: userId);

        await Repository.AddAsync(entity, cancellationToken);
        await UnitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    /// <inheritdoc />
    public async Task<AttributeParameterValueDto> UpdateAsync(UpdateAttributeParameterValueCommand command, CancellationToken cancellationToken = default)
    {
        var userId = currentUserContext.GetCurrentUserId();
        var entityId = AttributeParameterValueId.Parse(command.Id);

        var entity = await Repository.GetFirstOrDefaultAsync(e => e.Id.Equals(entityId), cancellationToken);

        if (entity is null)
        {
            throw new EntityNotFoundException($"Значение параметра с Id '{command.Id}' не найдено.");
        }

        entity.Update(
            parameterValue: command.ParameterValue,
            updaterId: userId);

        await Repository.UpdateAsync(entity, cancellationToken);
        await UnitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    /// <inheritdoc />
    protected override AttributeParameterValueDto MapToDto(AttributeParameterValue entity)
    {
        return new AttributeParameterValueDto(
            Id: entity.Id.Value,
            MetaAttributeId: entity.MetaAttributeId.Value,
            ParameterDefinitionId: entity.ParameterDefinitionId.Value,
            ParameterValue: entity.ParameterValue);
    }
}
