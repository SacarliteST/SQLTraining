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
/// Сервис для управления эталонными SQL-запросами.
/// </summary>
internal sealed class SqlQueryService
    : BaseCrudService<SqlQuery, SqlQueryDto, SqlQueryId, IReferenceQueryRepository>, ISqlQueryService
{
    private readonly ICurrentUserContext userContext;

    /// <summary>
    /// Инициализирует сервис управления эталонными SQL-запросами.
    /// </summary>
    public SqlQueryService(
        IReferenceQueryRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserContext userContext)
        : base(repository, unitOfWork)
    {
        this.userContext = userContext;
    }

    /// <inheritdoc />
    protected override SqlQueryDto MapToDto(SqlQuery entity) =>
        new(entity.Id.Value, entity.QueryText, entity.StrictColumnOrder, entity.StrictRowOrder);

    /// <inheritdoc />
    public async Task<SqlQueryDto> CreateAsync(CreateSqlQueryCommand command, CancellationToken ct = default)
    {
        var entity = SqlQuery.Create(
            id: null,
            queryText: command.QueryText,
            strictColumnOrder: command.StrictColumnOrder,
            strictRowOrder: command.StrictRowOrder,
            creatorId: userContext.GetCurrentUserId());

        await Repository.AddAsync(entity, ct);
        await UnitOfWork.SaveChangesAsync(ct);
        return MapToDto(entity);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(UpdateSqlQueryCommand command, CancellationToken ct = default)
    {
        var id = SqlQueryId.Parse(command.Id);
        var entity = await Repository.GetFirstOrDefaultAsync(e => e.Id.Equals(id), ct)
                     ?? throw new EntityNotFoundException($"Запрос с Id '{command.Id}' не найден.");

        entity.Update(
            command.QueryText,
            command.StrictColumnOrder,
            command.StrictRowOrder,
            userContext.GetCurrentUserId());

        await Repository.UpdateAsync(entity, ct);
        await UnitOfWork.SaveChangesAsync(ct);
    }
}
