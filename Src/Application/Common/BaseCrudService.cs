using SqlTraining.Application.Common.Exceptions;
using SqlTraining.Domain.Common;

namespace SqlTraining.Application.Common;

/// <summary>
/// Базовая абстрактная реализация CRUD-сервиса с автоматическим маппингом в DTO.
/// </summary>
/// <typeparam name="TEntity">Тип доменной сущности.</typeparam>
/// <typeparam name="TDto">Тип объекта передачи данных (DTO).</typeparam>
/// <typeparam name="TKey">Тип строго типизированного первичного ключа.</typeparam>
/// <typeparam name="TRepository">Тип строго типизированного репозитория.</typeparam>
public abstract class BaseCrudService<TEntity, TDto, TKey, TRepository>
    : IBaseCrudService<TEntity, TDto, TKey>
    where TEntity : class, IEntity<TKey>
    where TKey : IIdentifier
    where TRepository : IBaseRepository<TEntity, TKey>
{
    /// <summary>
    /// Экземпляр репозитория для доступа к данным.
    /// </summary>
    protected readonly TRepository Repository;
    protected readonly IUnitOfWork UnitOfWork;

    protected BaseCrudService(TRepository repository, IUnitOfWork unitOfWork)
    {
        this.Repository = repository;
        UnitOfWork = unitOfWork;
    }

    /// <summary>
    /// Метод преобразования доменной модели в DTO.
    /// Обязан быть реализован в каждом конкретном сервисе-наследнике.
    /// </summary>
    /// <param name="entity">Доменная сущность, полученная из БД.</param>
    /// <returns>Сформированный DTO.</returns>
    protected abstract TDto MapToDto(TEntity entity);

    /// <inheritdoc />
    public virtual async Task<PageResult<TDto>> GetAllAsync(Pagination pagination, CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await Repository.GetAllAsync(
            pagination.Offset,
            pagination.Limit,
            predicate: null,
            cancellationToken);

        var dtos = items.Select(MapToDto).ToList();

        return new PageResult<TDto>(dtos, totalCount);
    }

    /// <inheritdoc />
    public virtual async Task<TDto> GetByIdAsync(TKey id, CancellationToken cancellationToken = default)
    {
        var entity = await Repository.GetFirstOrDefaultAsync(e => e.Id.Equals(id), cancellationToken);

        if (entity is null)
        {
            throw new EntityNotFoundException($"Сущность {typeof(TEntity).Name} с Id '{id.Value}' не найдена.");
        }

        return MapToDto(entity);
    }

    /// <inheritdoc />
    public virtual async Task DeleteAsync(TKey id, CancellationToken cancellationToken = default)
    {
        var entity = await Repository.GetFirstOrDefaultAsync(e => e.Id.Equals(id), cancellationToken);

        if (entity is not null)
        {
            await Repository.RemoveAsync(entity, cancellationToken);
            await UnitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
