using SqlTraining.Application.Common;
using SqlTraining.Application.Common.Exceptions;
using SqlTraining.Application.Features.Queries.Commands;
using SqlTraining.Application.Features.Queries.DTOs;
using SqlTraining.Application.Features.Queries.Interfaces;
using SqlTraining.Application.Identity;
using SqlTraining.Application.SqlTrening;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.Queries;

/// <summary>
/// Сервис для выполнения CRUD-операций над попытками (Attempts).
/// </summary>
internal sealed class AttemptService :
    BaseCrudService<Attempt, AttemptDto, AttemptId, IAttemptRepository>,
    IAttemptService
{
    private readonly ICurrentUserContext currentUserContext;

    /// <summary>
    /// Инициализирует сервис управления попытками.
    /// </summary>
    public AttemptService(
        IAttemptRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserContext currentUserContext)
        : base(repository, unitOfWork)
    {
        this.currentUserContext = currentUserContext;
    }

    /// <inheritdoc />
    protected override AttemptDto MapToDto(Attempt entity)
    {
        return new AttemptDto(
            Id: entity.Id.Value,
            UserId: entity.UserId.Value,
            IsSuccess: entity.IsSuccess,
            StartAttempt: entity.StartAttempt,
            EndAttempt: entity.EndAttempt,
            TaskId: entity.TaskId.Value,
            QueryId: entity.QueryId.Value);
    }

    /// <inheritdoc />
    public async Task<AttemptDto> CreateAsync(CreateAttemptCommand command, CancellationToken cancellationToken = default)
    {
        var userId = currentUserContext.GetCurrentUserId();

        var entity = Attempt.Create(
            id: null,
            userId: userId,
            isSuccess: command.IsSuccess,
            startAttempt: command.StartAttempt,
            endAttempt: command.EndAttempt,
            taskId: SqlTaskId.Parse(command.TaskId),
            queryId: SqlQueryId.Parse(command.QueryId));

        await Repository.AddAsync(entity, cancellationToken);
        await UnitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(UpdateAttemptCommand command, CancellationToken cancellationToken = default)
    {
        var userId = currentUserContext.GetCurrentUserId();
        var entityId = AttemptId.Parse(command.Id);

        var entity = await Repository.GetFirstOrDefaultAsync(e => e.Id.Equals(entityId), cancellationToken)
            ?? throw new EntityNotFoundException($"Попытка с Id '{command.Id}' не найдена.");

        entity.Update(
            isSuccess: command.IsSuccess,
            endAttempt: command.EndAttempt,
            updaterId: userId);

        await Repository.UpdateAsync(entity, cancellationToken);
        await UnitOfWork.SaveChangesAsync(cancellationToken);
    }
}
