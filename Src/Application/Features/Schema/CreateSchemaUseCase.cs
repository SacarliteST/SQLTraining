using SqlTraining.Application.Common;
using SqlTraining.Application.Features.Schema.Commands;
using SqlTraining.Application.Features.Schema.interfaces;
using SqlTraining.Application.Identity;
using SqlTraining.Application.Services;
using SqlTraining.Application.SqlTrening;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Features.Schema;

public sealed class CreateSchemaUseCase : ICreateSchemaUseCase
{
    private readonly IDdlGeneratorService ddlGeneratorService;
    private readonly ISqlSandboxService sandboxService;
    private readonly IDbmsDictionaryRepository dbmsRepository;
    private readonly IUnitOfWork unitOfWork;
    private readonly ICurrentUserContext currentUserContext;

    private readonly ITargetDbRepository targetDbRepository;
    private readonly IMetaTableRepository metaTableRepository;
    private readonly IMetaAttributeRepository metaAttributeRepository;
    private readonly IAttributeParameterValueRepository parameterValueRepository;
    private readonly IMetaRelationshipRepository relationshipRepository;

    public CreateSchemaUseCase(
        IDdlGeneratorService ddlGeneratorService,
        ISqlSandboxService sandboxService,
        IDbmsDictionaryRepository dbmsRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserContext currentUserContext,
        ITargetDbRepository targetDbRepository,
        IMetaTableRepository metaTableRepository,
        IMetaAttributeRepository metaAttributeRepository,
        IAttributeParameterValueRepository parameterValueRepository,
        IMetaRelationshipRepository relationshipRepository)
    {
        this.ddlGeneratorService = ddlGeneratorService;
        this.sandboxService = sandboxService;
        this.dbmsRepository = dbmsRepository;
        this.unitOfWork = unitOfWork;
        this.currentUserContext = currentUserContext;
        this.targetDbRepository = targetDbRepository;
        this.metaTableRepository = metaTableRepository;
        this.metaAttributeRepository = metaAttributeRepository;
        this.parameterValueRepository = parameterValueRepository;
        this.relationshipRepository = relationshipRepository;
    }

    public async Task<string> ExecuteAsync(CreateSchemaCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        // 1. Генерация SQL и получение СУБД (Stateless)
        var ddlScript = await ddlGeneratorService.GenerateDdlAsync(command, cancellationToken);

        var dbmsId = DbmsDictionaryId.Parse(command.DbmsId);
        var dbms = await dbmsRepository.GetFirstOrDefaultAsync(x => x.Id == dbmsId, cancellationToken);

        if (dbms == null)
        {
            throw new InvalidOperationException($"СУБД с идентификатором '{command.DbmsId}' не найдена.");
        }

        // 2. Валидация в песочнице Docker
        var validationResult = await sandboxService.ValidateDdlScriptAsync(
            dbms.DbmsSystemName,
            dbms.DockerImage,
            ddlScript,
            cancellationToken);

        if (!validationResult.IsSuccess)
        {
            throw new InvalidOperationException($"Ошибка выполнения скрипта в песочнице:\n{validationResult.ErrorMessage}");
        }

        if (command.IsValidationOnly)
        {
            return ddlScript;
        }

        var currentUserId = currentUserContext.GetCurrentUserId();

        try
        {
            // ШАГ 3.1: Создаем корневую БД (Схему)
            var targetDb = TargetDb.Create(
                id: null,
                dbmsId: dbmsId,
                dbName: command.SchemaName,
                description: null,
                isReadOnly: false,
                creatorId: currentUserId);

            await targetDbRepository.AddAsync(targetDb, cancellationToken);

            // Словарь для маппинга TempId -> Real MetaAttributeId
            // Глюк предотвращен: O(1) поиск при создании связей, защита от несуществующих колонок.
            var tempIdToRealIdMap = new Dictionary<string, MetaAttributeId>();

            // ШАГ 3.2: Итерация по таблицам
            foreach (var tableCmd in command.Tables)
            {
                var metaTable = MetaTable.Create(
                    id: null,
                    targetDbId: targetDb.Id,
                    tableName: tableCmd.TableName,
                    description: tableCmd.Description,
                    creatorId: currentUserId);

                await metaTableRepository.AddAsync(metaTable, cancellationToken);

                // ШАГ 3.3: Итерация по атрибутам (колонкам)
                foreach (var attrCmd in tableCmd.Attributes)
                {
                    var physTypeId = PhysicalTypeId.Parse(attrCmd.PhysicalTypeId);
                    var metaAttribute = MetaAttribute.Create(
                        id: null,
                        metaTableId: metaTable.Id,
                        physicalTypeId: physTypeId,
                        attributeName: attrCmd.AttributeName,
                        isPrimaryKey: attrCmd.IsPrimaryKey,
                        isRequired: attrCmd.IsRequired,
                        sortOrder: (short)attrCmd.SortOrder,
                        creatorId: currentUserId);

                    // Сохраняем маппинг: "Временный ID с фронта" -> "Реальный ID в БД"
                    tempIdToRealIdMap.Add(attrCmd.TempId, metaAttribute.Id);

                    await metaAttributeRepository.AddAsync(metaAttribute, cancellationToken);

                    // ШАГ 3.4: Сохранение параметров (например, длины VARCHAR)
                    foreach (var paramCmd in attrCmd.AttributeParameterValues)
                    {
                        var paramDefId = ParameterDefinitionId.Parse(paramCmd.ParameterDefinitionId);
                        var paramValue = AttributeParameterValue.Create(
                            id: null,
                            metaAttributeId: metaAttribute.Id,
                            parameterDefinitionId: paramDefId,
                            parameterValue: paramCmd.ParameterValue,
                            creatorId: currentUserId);

                        await parameterValueRepository.AddAsync(paramValue, cancellationToken);
                    }
                }
            }

            // ШАГ 3.5: Создание связей (Foreign Keys)
            foreach (var relCmd in command.Relationships)
            {
                if (!tempIdToRealIdMap.TryGetValue(relCmd.SourceAttributeTempId, out var sourceAttributeId))
                {
                    throw new InvalidOperationException($"Исходный атрибут связи с TempId '{relCmd.SourceAttributeTempId}' не найден.");
                }

                if (!tempIdToRealIdMap.TryGetValue(relCmd.TargetAttributeTempId, out var targetAttributeId))
                {
                    throw new InvalidOperationException($"Целевой атрибут связи с TempId '{relCmd.TargetAttributeTempId}' не найден.");
                }

                var constraintName = string.IsNullOrWhiteSpace(relCmd.RelationshipName)
                    ? $"fk_{Guid.NewGuid().ToString("N")[..8]}"
                    : relCmd.RelationshipName;

                var metaRelationship = MetaRelationship.Create(
                    id: null,
                    relationshipName: constraintName,
                    sourceAttributeId: sourceAttributeId,
                    targetAttributeId: targetAttributeId,
                    deleteRule: null,
                    updateRule: null,
                    creatorId: currentUserId);

                await relationshipRepository.AddAsync(metaRelationship, cancellationToken);
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ddlScript;
        }
        catch
        {
            await unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
