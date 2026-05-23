using System.ComponentModel.DataAnnotations;
using DotNet.Testcontainers.Builders;
using Microsoft.Extensions.Caching.Memory;
using SqlTraining.Application.Common;
using SqlTraining.Application.Common.Exceptions;
using SqlTraining.Application.Features.DataBaseSpecification.Commands;
using SqlTraining.Application.Features.DataBaseSpecification.DTOs;
using SqlTraining.Application.Features.DataBaseSpecification.Interfaces;
using SqlTraining.Application.Identity;
using SqlTraining.Application.SqlTrening;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.DataBaseSpecification;

public sealed class DbmsDictionaryService :
    BaseCrudService<DbmsDictionary, DbmsDictionaryDto, DbmsDictionaryId, IDbmsDictionaryRepository>,
    IDbmsDictionaryService
{
    private readonly ICurrentUserContext currentUserContext;
    private readonly IMemoryCache cache;

    public DbmsDictionaryService(
        IDbmsDictionaryRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserContext currentUserContext,
        IMemoryCache cache)
        : base(repository, unitOfWork)
    {
        this.currentUserContext = currentUserContext;
        this.cache = cache;
    }

    /// <inheritdoc />
    public async Task<DbmsDictionaryDto> CreateAsync(CreateDbmsDictionaryCommand command, CancellationToken ct = default)
    {
        var userId = currentUserContext.GetCurrentUserId();

        await ValidateAnyContainerAsync(
            command.DockerImage,
            command.DefaultPort,
            command.EnvUserKey,
            command.DefaultUsername,
            command.EnvPasswordKey,
            command.DefaultPassword,
            command.EnvDatabaseKey,
            command.DefaultDatabase,
            command.ExtraEnvConfig,
            ct);

        var entity = DbmsDictionary.Create(
            id: null,
            dbmsName: command.DbmsName,
            dbmsSystemName: command.DbmsSystemName,
            dockerImage: command.DockerImage,
            defaultPort: command.DefaultPort,
            envUserKey: command.EnvUserKey,
            envPasswordKey: command.EnvPasswordKey,
            envDatabaseKey: command.EnvDatabaseKey,
            extraEnvConfig: command.ExtraEnvConfig,
            defaultDatabase: command.DefaultDatabase,
            defaultUsername: command.DefaultUsername,
            defaultPassword: command.DefaultPassword,
            creatorId: userId);

        await Repository.AddAsync(entity, ct);
        await UnitOfWork.SaveChangesAsync(ct);

        return MapToDto(entity);
    }

    public async Task<DbmsDictionaryDto> UpdateAsync(UpdateDbmsDictionaryCommand command, CancellationToken cancellationToken = default)
    {
        var userId = currentUserContext.GetCurrentUserId();
        var entityId = DbmsDictionaryId.Parse(command.Id);

        var entity = await Repository.GetFirstOrDefaultAsync(e => e.Id.Equals(entityId), cancellationToken);

        if (entity is null)
        {
            throw new EntityNotFoundException($"СУБД с Id '{command.Id}' не найдена.");
        }

        bool configChanged = entity.DockerImage != command.DockerImage ||
                             entity.DefaultPort != command.DefaultPort ||
                             entity.EnvUserKey != command.EnvUserKey ||
                             entity.EnvPasswordKey != command.EnvPasswordKey ||
                             entity.EnvDatabaseKey != command.EnvDatabaseKey ||
                             entity.ExtraEnvConfig != command.ExtraEnvConfig;

        if (configChanged)
        {
            await ValidateAnyContainerAsync(
                command.DockerImage,
                command.DefaultPort,
                command.EnvUserKey,
                command.DefaultUsername,
                command.EnvPasswordKey,
                command.DefaultPassword,
                command.EnvDatabaseKey,
                command.DefaultDatabase,
                command.ExtraEnvConfig,
                cancellationToken);
        }

        entity.Update(
            dbmsName: command.DbmsName,
            dbmsSystemName: command.DbmsSystemName,
            dockerImage: command.DockerImage,
            defaultPort: command.DefaultPort,
            envUserKey: command.EnvUserKey,
            envPasswordKey: command.EnvPasswordKey,
            envDatabaseKey: command.EnvDatabaseKey,
            extraEnvConfig: command.ExtraEnvConfig,
            defaultDatabase: command.DefaultDatabase,
            defaultUsername: command.DefaultUsername,
            defaultPassword: command.DefaultPassword,
            updaterId: userId);

        await Repository.UpdateAsync(entity, cancellationToken);
        await UnitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    /// <summary>
    /// Метод, который пытается поднять контейнер. Если падает - выкидывает ошибку валидации.
    /// </summary>
    private async Task ValidateAnyContainerAsync(
        string dockerImage,
        int defaultPort,
        string envUserKey,
        string defaultUsername,
        string envPasswordKey,
        string defaultPassword,
        string? envDatabaseKey,
        string defaultDatabase,
        string? extraEnvConfig,
        CancellationToken ct)
    {
        var cacheKey = $"vld_{dockerImage}_{defaultPort}_{envUserKey}";

        if (cache.TryGetValue(cacheKey, out bool isValid) && isValid)
        {
            return;
        }

        try
        {
            var builder = new ContainerBuilder()
                .WithImage(dockerImage)
                .WithPortBinding(defaultPort, assignRandomHostPort: true)
                .WithEnvironment(envUserKey, defaultUsername)
                .WithEnvironment(envPasswordKey, defaultPassword)
                .WithCleanUp(true)
                .WithWaitStrategy(Wait.ForUnixContainer()
                    .UntilPortIsAvailable(defaultPort));

            if (!string.IsNullOrWhiteSpace(envDatabaseKey))
            {
                builder = builder.WithEnvironment(envDatabaseKey, defaultDatabase);
            }

            if (!string.IsNullOrWhiteSpace(extraEnvConfig))
            {
                var pairs = extraEnvConfig.Split(';', StringSplitOptions.RemoveEmptyEntries);
                foreach (var part in pairs)
                {
                    var kv = part.Split('=', 2);
                    if (kv.Length == 2)
                    {
                        builder = builder.WithEnvironment(kv[0], kv[1]);
                    }
                }
            }

            builder = builder.WithWaitStrategy(Wait.ForUnixContainer()
                .UntilPortIsAvailable(defaultPort));

            await using var container = builder.Build();


            await container.StartAsync(ct);

            cache.Set(cacheKey, true, TimeSpan.FromHours(1));
        }
        catch (Exception ex)
        {
            // Ошибки не кэшируем, чтобы была возможность исправить параметры и повторить запрос.
            throw new ValidationException(
                $"Ошибка Docker: {ex.Message}. Контейнер '{dockerImage}' не запустился. " +
                $"Убедитесь, что порт {defaultPort} соответствует порту внутри образа, а ENV-ключи {envUserKey}/{envPasswordKey} верны.");
        }
    }

    /// <inheritdoc />
    protected override DbmsDictionaryDto MapToDto(DbmsDictionary entity)
    {
        return new DbmsDictionaryDto(
            Id: entity.Id.Value,
            DbmsName: entity.DbmsName,
            DbmsSystemName: entity.DbmsSystemName,
            DockerImage: entity.DockerImage,
            DefaultPort: entity.DefaultPort,
            EnvUserKey: entity.EnvUserKey,
            EnvPasswordKey: entity.EnvPasswordKey,
            EnvDatabaseKey: entity.EnvDatabaseKey,
            ExtraEnvConfig: entity.ExtraEnvConfig,
            DefaultDatabase: entity.DefaultDatabase,
            DefaultUsername: entity.DefaultUsername,
            DefaultPassword: entity.DefaultPassword
        );
    }
}
