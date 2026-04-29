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
/// Сервис для выполнения CRUD-операций над справочником СУБД.
/// </summary>
public sealed class DbmsDictionaryService :
    BaseCrudService<DbmsDictionary, DbmsDictionaryDto, DbmsDictionaryId, IDbmsDictionaryRepository>,
    IDbmsDictionaryService
{
    private readonly ICurrentUserContext currentUserContext;

    /// <summary>
    /// Инициализирует новый экземпляр сервиса <see cref="DbmsDictionaryService"/>.
    /// </summary>
    /// <param name="repository">Репозиторий для работы с сущностью DbmsDictionary.</param>
    /// <param name="unitOfWork">Провайдер транзакций (Unit of Work).</param>
    /// <param name="currentUserContext">Контекст для получения идентификатора текущего пользователя.</param>
    public DbmsDictionaryService(
        IDbmsDictionaryRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserContext currentUserContext)
        : base(repository, unitOfWork)
    {
        this.currentUserContext = currentUserContext;
    }

    /// <inheritdoc />
    public async Task<DbmsDictionaryDto> CreateAsync(CreateDbmsDictionaryCommand command, CancellationToken cancellationToken = default)
    {
        var userId = currentUserContext.GetCurrentUserId();

        var entity = DbmsDictionary.Create(
            id: null,
            dbmsName: command.DbmsName,
            dbmsSystemName: command.DbmsSystemName,
            creatorId: userId);

        await Repository.AddAsync(entity, cancellationToken);
        await UnitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    /// <inheritdoc />
    public async Task<DbmsDictionaryDto> UpdateAsync(UpdateDbmsDictionaryCommand command, CancellationToken cancellationToken = default)
    {
        var userId = currentUserContext.GetCurrentUserId();
        var entityId = DbmsDictionaryId.Parse(command.Id);

        var entity = await Repository.GetFirstOrDefaultAsync(e => e.Id.Equals(entityId), cancellationToken);

        if (entity is null)
        {
            throw new EntityNotFoundException($"СУБД с Id '{command.Id}' не найдена.");
        }

        entity.Update(
            dbmsName: command.DbmsName,
            dbmsSystemName: command.DbmsSystemName,
            updaterId: userId);

        await Repository.UpdateAsync(entity, cancellationToken);
        await UnitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    /// <inheritdoc />
    protected override DbmsDictionaryDto MapToDto(DbmsDictionary entity)
    {
        return new DbmsDictionaryDto(
            Id: entity.Id.Value,
            DbmsName: entity.DbmsName,
            DbmsSystemName: entity.DbmsSystemName);
    }
}
