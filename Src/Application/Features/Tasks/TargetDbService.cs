using SqlTraining.Application.Common;
using SqlTraining.Application.Common.Exceptions;
using SqlTraining.Application.Features.Tasks.Commands;
using SqlTraining.Application.Features.Tasks.DTOs;
using SqlTraining.Application.Features.Tasks.Interface;
using SqlTraining.Application.Identity;
using SqlTraining.Application.SqlTrening;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.Tasks;

/// <summary>
/// Сервис для управления целевыми базами данных (песочницами).
/// </summary>
internal sealed class TargetDbService
    : BaseCrudService<TargetDb, TargetDbDto, TargetDbId, ITargetDbRepository>, ITargetDbService
{
    private readonly ICurrentUserContext userContext;

    /// <summary>
    /// Инициализирует сервис управления целевыми песочницами.
    /// </summary>
    public TargetDbService(
        ITargetDbRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserContext userContext)
        : base(repository, unitOfWork)
    {
        this.userContext = userContext;
    }

    /// <inheritdoc />
    protected override TargetDbDto MapToDto(TargetDb entity) =>
        new(entity.Id.Value, entity.DbmsId.Value, entity.DbName, entity.Description, entity.IsReadOnly);

    /// <inheritdoc />
    public async Task<TargetDbDto> CreateAsync(CreateTargetDbCommand command, CancellationToken ct = default)
    {
        var entity = TargetDb.Create(
            null,
            DbmsDictionaryId.Parse(command.DbmsId),
            command.DbName,
            command.Description,
            command.IsReadOnly,
            userContext.GetCurrentUserId());

        await Repository.AddAsync(entity, ct);
        await UnitOfWork.SaveChangesAsync(ct);

        return MapToDto(entity);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(UpdateTargetDbCommand command, CancellationToken ct = default)
    {
        var entityId = TargetDbId.Parse(command.Id);
        var entity = await Repository.GetFirstOrDefaultAsync(x => x.Id.Equals(entityId), ct)
                     ?? throw new EntityNotFoundException($"Целевая база данных с Id '{command.Id}' не найдена.");

        entity.Update(command.DbName, command.Description, command.IsReadOnly, userContext.GetCurrentUserId());

        await Repository.UpdateAsync(entity, ct);
        await UnitOfWork.SaveChangesAsync(ct);
    }
}
