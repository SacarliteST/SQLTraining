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
/// Сервис для управления мета-колонками (атрибутами) таблиц.
/// </summary>
internal sealed class MetaAttributeService : BaseCrudService<MetaAttribute, MetaAttributeDto, MetaAttributeId,IMetaAttributeRepository>, IMetaAttributeService
{
    private readonly ICurrentUserContext userContext;

    /// <summary>
    /// Инициализирует сервис управления атрибутами.
    /// </summary>
    public MetaAttributeService(
        IMetaAttributeRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserContext userContext)
        : base(repository,unitOfWork)
    {
        this.userContext = userContext;
    }


    /// <inheritdoc />
    protected override MetaAttributeDto MapToDto(MetaAttribute entity) => new(
        entity.Id.Value, entity.MetaTableId.Value, entity.AbstractTypeId.Value,
        entity.AttributeName, entity.IsPrimaryKey, entity.IsRequired, entity.SortOrder);

    /// <inheritdoc />
    public async Task<MetaAttributeDto> CreateAsync(CreateMetaAttributeCommand command, CancellationToken ct = default)
    {
        var entity = MetaAttribute.Create(
            id: null,
            metaTableId: MetaTableId.Parse(command.MetaTableId),
            abstractTypeId: AbstractTypeId.Parse(command.AbstractTypeId),
            attributeName: command.AttributeName,
            isPrimaryKey: command.IsPrimaryKey,
            isRequired: command.IsRequired,
            sortOrder: command.SortOrder,
            creatorId: userContext.GetCurrentUserId());

        await Repository.AddAsync(entity, ct);
        await UnitOfWork.SaveChangesAsync(ct);
        return MapToDto(entity);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(UpdateMetaAttributeCommand command, CancellationToken ct = default)
    {
        var id = MetaAttributeId.Parse(command.Id);
        var entity = await Repository.GetFirstOrDefaultAsync(e => e.Id.Equals(id), ct)
            ?? throw new EntityNotFoundException($"Атрибут {command.Id} не найден.");

        entity.Update(
            command.AttributeName,
            command.IsPrimaryKey,
            command.IsRequired,
            command.SortOrder,
            userContext.GetCurrentUserId());

        await Repository.UpdateAsync(entity, ct);
        await UnitOfWork.SaveChangesAsync(ct);
    }
}
