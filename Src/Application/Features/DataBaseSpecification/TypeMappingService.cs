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
/// Сервис для управления правилами маппинга абстрактных типов на физические типы СУБД.
/// </summary>
internal sealed class TypeMappingService
    : BaseCrudService<TypeMapping, TypeMappingDto, TypeMappingId, ITypeMappingRepository>, ITypeMappingService
{
    private readonly ICurrentUserContext userContext;

    /// <summary>
    /// Инициализирует сервис управления маппингом типов.
    /// </summary>
    public TypeMappingService(
        ITypeMappingRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserContext userContext)
        : base(repository, unitOfWork)
    {
        this.userContext = userContext;
    }

    /// <inheritdoc />
    protected override TypeMappingDto MapToDto(TypeMapping entity) =>
        new(entity.Id.Value, entity.AbstractTypeId.Value, entity.PhysicalTypeId.Value, entity.DbmsId.Value, entity.IsDefault);

    /// <inheritdoc />
    public async Task<TypeMappingDto> CreateAsync(CreateTypeMappingCommand command, CancellationToken ct = default)
    {
        var entity = TypeMapping.Create(
            null,
            AbstractTypeId.Parse(command.AbstractTypeId),
            PhysicalTypeId.Parse(command.PhysicalTypeId),
            DbmsDictionaryId.Parse(command.DbmsId),
            command.IsDefault,
            userContext.GetCurrentUserId());

        await Repository.AddAsync(entity, ct);
        await UnitOfWork.SaveChangesAsync(ct);
        return MapToDto(entity);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(UpdateTypeMappingCommand command, CancellationToken ct = default)
    {
        var entityId = TypeMappingId.Parse(command.Id);
        var entity = await Repository.GetFirstOrDefaultAsync(x => x.Id.Equals(entityId), ct)
                     ?? throw new EntityNotFoundException($"Маппинг с Id '{command.Id}' не найден.");

        entity.Update(command.IsDefault, userContext.GetCurrentUserId());
        await Repository.UpdateAsync(entity, ct);
        await UnitOfWork.SaveChangesAsync(ct);
    }
}
