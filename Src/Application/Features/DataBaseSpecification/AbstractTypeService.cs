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
/// Сервис для выполнения CRUD-операций над абстрактными типами данных.
/// </summary>
public sealed class AbstractTypeService :
    BaseCrudService<AbstractType, AbstractTypeDto, AbstractTypeId, IAbstractTypeRepository>,
    IAbstractTypeService
{
    private readonly ICurrentUserContext currentUserContext;

    /// <summary>
    /// Инициализирует новый экземпляр сервиса <see cref="AbstractTypeService"/>.
    /// </summary>
    public AbstractTypeService(
        IAbstractTypeRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserContext currentUserContext)
        : base(repository, unitOfWork)
    {
        this.currentUserContext = currentUserContext;
    }

    /// <inheritdoc />
    public async Task<AbstractTypeDto> CreateAsync(CreateAbstractTypeCommand command, CancellationToken cancellationToken = default)
    {
        var userId = currentUserContext.GetCurrentUserId();

        var entity = AbstractType.Create(
            id: null,
            typeName: command.TypeName,
            description: command.Description,
            creatorId: userId);

        await Repository.AddAsync(entity, cancellationToken);
        await UnitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    /// <inheritdoc />
    public async Task<AbstractTypeDto> UpdateAsync(UpdateAbstractTypeCommand command, CancellationToken cancellationToken = default)
    {
        var userId = currentUserContext.GetCurrentUserId();
        var entityId = AbstractTypeId.Parse(command.Id);

        var entity = await Repository.GetFirstOrDefaultAsync(e => e.Id.Equals(entityId), cancellationToken);

        if (entity is null)
        {
            throw new EntityNotFoundException($"Абстрактный тип данных с Id '{command.Id}' не найден.");
        }

        entity.Update(
            typeName: command.TypeName,
            description: command.Description,
            updaterId: userId);

        await Repository.UpdateAsync(entity, cancellationToken);
        await UnitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    /// <inheritdoc />
    protected override AbstractTypeDto MapToDto(AbstractType entity)
    {
        return new AbstractTypeDto(
            Id: entity.Id.Value,
            TypeName: entity.TypeName,
            Description: entity.Description);
    }
}
