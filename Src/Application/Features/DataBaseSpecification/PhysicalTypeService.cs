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
/// Сервис для управления физическими типами данных СУБД.
/// </summary>
internal sealed class PhysicalTypeService
    : BaseCrudService<PhysicalType, PhysicalTypeDto, PhysicalTypeId, IPhysicalTypeRepository>, IPhysicalTypeService
{
    private readonly ICurrentUserContext userContext;

    /// <summary>
    /// Инициализирует сервис управления физическими типами СУБД.
    /// </summary>
    public PhysicalTypeService(
        IPhysicalTypeRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserContext userContext)
        : base(repository, unitOfWork)
    {
        this.userContext = userContext;
    }

    /// <inheritdoc />
    protected override PhysicalTypeDto MapToDto(PhysicalType entity) =>
        new(entity.Id.Value, entity.DbmsId.Value, entity.TypeName);

    /// <inheritdoc />
    public async Task<PhysicalTypeDto> CreateAsync(CreatePhysicalTypeCommand command, CancellationToken ct = default)
    {
        var entity = PhysicalType.Create(
            id: null,
            dbmsId: DbmsDictionaryId.Parse(command.DbmsId),
            typeName: command.TypeName,
            creatorId: userContext.GetCurrentUserId());

        await Repository.AddAsync(entity, ct);
        await UnitOfWork.SaveChangesAsync(ct);
        return MapToDto(entity);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(UpdatePhysicalTypeCommand command, CancellationToken ct = default)
    {
        var id = PhysicalTypeId.Parse(command.Id);
        var entity = await Repository.GetFirstOrDefaultAsync(e => e.Id.Equals(id), ct)
                     ?? throw new EntityNotFoundException($"Физический тип {command.Id} не найден.");

        entity.Update(command.TypeName, userContext.GetCurrentUserId());

        await Repository.UpdateAsync(entity, ct);
        await UnitOfWork.SaveChangesAsync(ct);
    }
}
