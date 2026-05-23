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
/// Сервис управления связями (Foreign Keys) в мета-модели БД.
/// </summary>
internal sealed class MetaRelationshipService : BaseCrudService<MetaRelationship, MetaRelationshipDto, MetaRelationshipId,IMetaRelationshipRepository>, IMetaRelationshipService
{
    private readonly ICurrentUserContext userContext;

    /// <summary>
    /// Инициализирует сервис управления связями.
    /// </summary>
    public MetaRelationshipService(
        IMetaRelationshipRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserContext userContext)
        : base(repository,unitOfWork)
    {
        this.userContext = userContext;
    }


    /// <inheritdoc />
    protected override MetaRelationshipDto MapToDto(MetaRelationship entity) => new(
        entity.Id.Value, entity.RelationshipName, entity.SourceAttributeId.Value,
        entity.TargetAttributeId.Value, entity.DeleteRule, entity.UpdateRule);

    /// <inheritdoc />
    public async Task<MetaRelationshipDto> CreateAsync(CreateMetaRelationshipCommand command, CancellationToken ct = default)
    {
        var entity = MetaRelationship.Create(
            id: null,
            relationshipName: command.RelationshipName,
            sourceAttributeId: MetaAttributeId.Parse(command.SourceAttributeId),
            targetAttributeId: MetaAttributeId.Parse(command.TargetAttributeId),
            deleteRule: command.DeleteRule,
            updateRule: command.UpdateRule,
            creatorId: userContext.GetCurrentUserId());

        await Repository.AddAsync(entity, ct);
        await UnitOfWork.SaveChangesAsync(ct);

        return MapToDto(entity);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(UpdateMetaRelationshipCommand command, CancellationToken ct = default)
    {
        var id = MetaRelationshipId.Parse(command.Id);
        var entity = await Repository.GetFirstOrDefaultAsync(e => e.Id.Equals(id), ct)
            ?? throw new EntityNotFoundException($"Связь {command.Id} не найдена.");

        entity.Update(
            command.RelationshipName,
            command.DeleteRule,
            command.UpdateRule,
            userContext.GetCurrentUserId());

        await Repository.UpdateAsync(entity, ct);
        await UnitOfWork.SaveChangesAsync(ct);
    }
}
