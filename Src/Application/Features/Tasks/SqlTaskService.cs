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
/// Сервис для управления заданиями SQL-тренажера.
/// </summary>
internal sealed class SqlTaskService
    : BaseCrudService<SqlTask, SqlTaskDto, SqlTaskId, ISqlTaskRepository>, ISqlTaskService
{
    private readonly ICurrentUserContext userContext;

    /// <summary>
    /// Инициализирует сервис управления SQL-заданиями.
    /// </summary>
    public SqlTaskService(
        ISqlTaskRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserContext userContext)
        : base(repository, unitOfWork)
    {
        this.userContext = userContext;
    }

    /// <inheritdoc />
    protected override SqlTaskDto MapToDto(SqlTask entity) => entity.ToDto();

    /// <inheritdoc />
    public async Task<SqlTaskDto> CreateAsync(CreateSqlTaskCommand command, CancellationToken ct = default)
    {
        var currentUserId = userContext.GetCurrentUserId();

        var targetDbId = TargetDbId.Parse(command.TargetDbId);
        var topicId = TopicId.Parse(command.TopicId);
        var referenceQueryId = SqlQueryId.Parse(command.ReferenceQueryId);

        var entity = SqlTask.Create(
            id: null,
            targetDbId,
            topicId,
            referenceQueryId,
            command.TaskName,
            command.TaskText,
            command.DifficultyLevel,
            currentUserId);

        await Repository.AddAsync(entity, ct);
        await UnitOfWork.SaveChangesAsync(ct);

        return MapToDto(entity);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(UpdateSqlTaskCommand command, CancellationToken cancellationToken = default)
    {
        var currentUserId = userContext.GetCurrentUserId();
        var taskId = SqlTaskId.Parse(command.Id);

        var task = await Repository.GetFirstOrDefaultAsync(t => t.Id.Equals(taskId), cancellationToken);

        if (task is null)
        {
            throw new EntityNotFoundException($"Задание с Id '{command.Id}' не найдено.");
        }

        task.Update(
            command.TaskName,
            command.TaskText,
            command.DifficultyLevel,
            currentUserId);

        await Repository.UpdateAsync(task, cancellationToken);

        await UnitOfWork.SaveChangesAsync(cancellationToken);
    }
}
