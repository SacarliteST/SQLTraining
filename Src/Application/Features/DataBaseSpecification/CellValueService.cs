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
/// Сервис для выполнения CRUD-операций над значениями ячеек (EAV).
/// </summary>
public sealed class CellValueService :
    BaseCrudService<CellValue, CellValueDto, CellValueId, ICellValueRepository>,
    ICellValueService
{
    private readonly ICurrentUserContext currentUserContext;

    /// <summary>
    /// Инициализирует новый экземпляр сервиса <see cref="CellValueService"/>.
    /// </summary>
    /// <param name="repository">Репозиторий для работы со значениями ячеек.</param>
    /// <param name="unitOfWork">Провайдер транзакций (Unit of Work).</param>
    /// <param name="currentUserContext">Контекст для получения идентификатора текущего пользователя.</param>
    public CellValueService(
        ICellValueRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserContext currentUserContext)
        : base(repository, unitOfWork)
    {
        this.currentUserContext = currentUserContext;
    }

    /// <inheritdoc />
    public async Task<CellValueDto> CreateAsync(CreateCellValueCommand command, CancellationToken cancellationToken = default)
    {
        var userId = currentUserContext.GetCurrentUserId();

        var dataRecordId = DataRecordId.Parse(command.DataRecordId);
        var metaAttributeId = MetaAttributeId.Parse(command.MetaAttributeId);

        var entity = CellValue.Create(
            id: null,
            dataRecordId: dataRecordId,
            metaAttributeId: metaAttributeId,
            textValue: command.TextValue,
            creatorId: userId);

        await Repository.AddAsync(entity, cancellationToken);
        await UnitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(UpdateCellValueCommand command, CancellationToken cancellationToken = default)
    {
        var userId = currentUserContext.GetCurrentUserId();
        var entityId = CellValueId.Parse(command.Id);

        var entity = await Repository.GetFirstOrDefaultAsync(e => e.Id.Equals(entityId), cancellationToken);

        if (entity is null)
        {
            throw new EntityNotFoundException($"Значение ячейки с Id '{command.Id}' не найдено.");
        }

        entity.Update(
            textValue: command.TextValue,
            updaterId: userId);

        await Repository.UpdateAsync(entity, cancellationToken);
        await UnitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    protected override CellValueDto MapToDto(CellValue entity)
    {
        return new CellValueDto(
            Id: entity.Id.Value,
            DataRecordId: entity.DataRecordId.Value,
            MetaAttributeId: entity.MetaAttributeId.Value,
            TextValue: entity.TextValue);
    }
}
