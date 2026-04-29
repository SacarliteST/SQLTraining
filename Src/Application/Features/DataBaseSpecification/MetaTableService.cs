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
/// Сервис для управления мета-описаниями таблиц.
/// </summary>
internal sealed class MetaTableService : BaseCrudService<MetaTable, MetaTableDto, MetaTableId,IMetaTableRepository>, IMetaTableService
{
    private readonly ICurrentUserContext userContext;

    /// <summary>
    /// Инициализирует новый экземпляр сервиса <see cref="MetaTableService"/>.
    /// </summary>
    /// <param name="repository">Репозиторий для доступа к данным мета-таблиц.</param>
    /// <param name="userContext">Провайдер информации о текущем пользователе системы.</param>
    public MetaTableService(
        IMetaTableRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserContext userContext)
        : base(repository,unitOfWork)
    {
        this.userContext = userContext;
    }


    /// <inheritdoc />
    protected override MetaTableDto MapToDto(MetaTable entity) => new(
        entity.Id.Value,
        entity.TargetDbId.Value,
        entity.TableName,
        entity.Description);

    /// <inheritdoc />
    public async Task<MetaTableDto> CreateAsync(CreateMetaTableCommand command, CancellationToken ct = default)
    {
        var entity = MetaTable.Create(
            id: null,
            targetDbId: TargetDbId.Parse(command.TargetDbId),
            tableName: command.TableName,
            description: command.Description,
            creatorId: userContext.GetCurrentUserId());

        await Repository.AddAsync(entity, ct);
        await UnitOfWork.SaveChangesAsync(ct);

        return MapToDto(entity);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(UpdateMetaTableCommand command, CancellationToken ct = default)
    {
        var id = MetaTableId.Parse(command.Id);
        var entity = await Repository.GetFirstOrDefaultAsync(e => e.Id.Equals(id), ct)
            ?? throw new EntityNotFoundException($"Мета-таблица {command.Id} не найдена.");

        entity.Update(
            command.TableName,
            command.Description,
            userContext.GetCurrentUserId());

        await Repository.UpdateAsync(entity, ct);
        await UnitOfWork.SaveChangesAsync(ct);
    }
}
