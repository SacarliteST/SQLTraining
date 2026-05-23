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
/// Сервис для управления тематическими разделами.
/// </summary>
internal sealed class TopicService
    : BaseCrudService<Topic, TopicDto, TopicId, ITopicRepository>, ITopicService
{
    private readonly ICurrentUserContext userContext;

    /// <summary>
    /// Инициализирует сервис управления тематическими разделами.
    /// </summary>
    public TopicService(
        ITopicRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserContext userContext)
        : base(repository, unitOfWork)
    {
        this.userContext = userContext;
    }

    /// <inheritdoc />
    protected override TopicDto MapToDto(Topic entity) =>
        new(entity.Id.Value, entity.TopicName, entity.ParentTopicId?.Value);

    /// <inheritdoc />
    public async Task<TopicDto> CreateAsync(CreateTopicCommand command, CancellationToken ct = default)
    {
        var entity = Topic.Create(
            null,
            command.TopicName,
            command.ParentTopicId != null ? TopicId.Parse(command.ParentTopicId) : null,
            userContext.GetCurrentUserId());

        await Repository.AddAsync(entity, ct);
        await UnitOfWork.SaveChangesAsync(ct);
        return MapToDto(entity);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(UpdateTopicCommand command, CancellationToken ct = default)
    {
        var entity = await GetEntityByIdAsync(TopicId.Parse(command.Id), ct);

        entity.Update(command.TopicName, userContext.GetCurrentUserId());

        await Repository.UpdateAsync(entity, ct);
        await UnitOfWork.SaveChangesAsync(ct);
    }

    private async Task<Topic> GetEntityByIdAsync(TopicId id, CancellationToken ct) =>
        await Repository.GetFirstOrDefaultAsync(t => t.Id.Equals(id), ct)
        ?? throw new EntityNotFoundException($"Тема с Id '{id.Value}' не найдена.");
}
