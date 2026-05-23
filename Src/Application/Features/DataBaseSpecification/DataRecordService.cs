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
/// Сервис для выполнения CRUD-операций над строками данных (якорями EAV).
/// </summary>
public sealed class DataRecordService :
    BaseCrudService<DataRecord, DataRecordDto, DataRecordId, IDataRecordRepository>,
    IDataRecordService
{
    private readonly ICurrentUserContext currentUserContext;

    /// <summary>
    /// Инициализирует новый экземпляр сервиса <see cref="DataRecordService"/>.
    /// </summary>
    /// <param name="repository">Репозиторий для работы со строками данных.</param>
    /// <param name="unitOfWork">Провайдер транзакций (Unit of Work).</param>
    /// <param name="currentUserContext">Контекст для получения идентификатора текущего пользователя.</param>
    public DataRecordService(
        IDataRecordRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserContext currentUserContext)
        : base(repository, unitOfWork)
    {
        this.currentUserContext = currentUserContext;
    }

    /// <inheritdoc />
    public async Task<DataRecordDto> CreateAsync(CreateDataRecordCommand command, CancellationToken cancellationToken = default)
    {
        var userId = currentUserContext.GetCurrentUserId();
        var metaTableId = MetaTableId.Parse(command.MetaTableId);

        var entity = DataRecord.Create(
            id: null,
            metaTableId: metaTableId,
            sortOrder: command.SortOrder,
            creatorId: userId);

        await Repository.AddAsync(entity, cancellationToken);
        await UnitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    /// <inheritdoc />
    public async Task<DataRecordDto> UpdateAsync(UpdateDataRecordCommand command, CancellationToken cancellationToken = default)
    {
        var userId = currentUserContext.GetCurrentUserId();
        var entityId = DataRecordId.Parse(command.Id);

        var entity = await Repository.GetFirstOrDefaultAsync(e => e.Id.Equals(entityId), cancellationToken);

        if (entity is null)
        {
            throw new EntityNotFoundException($"Строка данных с Id '{command.Id}' не найдена.");
        }

        entity.Update(
            sortOrder: command.SortOrder,
            updaterId: userId);

        await Repository.UpdateAsync(entity, cancellationToken);
        await UnitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    /// <inheritdoc />
    protected override DataRecordDto MapToDto(DataRecord entity)
    {
        return new DataRecordDto(
            Id: entity.Id.Value,
            MetaTableId: entity.MetaTableId.Value,
            SortOrder: entity.SortOrder);
    }
}
