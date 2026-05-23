using System;
using System.Collections.Generic;
using System.Text;
using SqlTraining.Application.Features.Schema.Commands;
using SqlTraining.Application.SqlTrening;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Services;

public interface IDdlGeneratorService
{
    Task<string> GenerateDdlAsync(CreateSchemaCommand command, CancellationToken cancellationToken = default);
}

public sealed class DdlGeneratorService : IDdlGeneratorService
{
    private readonly ISqlDialectBuilderFactory dialectFactory;
    private readonly PhysicalTypeResolver typeResolver;
    private readonly IDbmsDictionaryRepository dbmsRepository;
    private readonly IPhysicalTypeRepository physicalTypeRepository;

    public DdlGeneratorService(
        ISqlDialectBuilderFactory dialectFactory,
        PhysicalTypeResolver typeResolver,
        IDbmsDictionaryRepository dbmsRepository,
        IPhysicalTypeRepository physicalTypeRepository)
    {
        // Использование this. здесь обязательно для разрешения конфликта имен
        this.dialectFactory = dialectFactory;
        this.typeResolver = typeResolver;
        this.dbmsRepository = dbmsRepository;
        this.physicalTypeRepository = physicalTypeRepository;
    }

    public async Task<string> GenerateDdlAsync(CreateSchemaCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var dbmsId = DbmsDictionaryId.Parse(command.DbmsId);

        var dbms = await dbmsRepository.GetFirstOrDefaultAsync(x => x.Id == dbmsId, cancellationToken);
        if (dbms == null)
        {
            throw new InvalidOperationException($"DBMS with ID '{command.DbmsId}' not found.");
        }

        var dialect = dialectFactory.GetBuilder(dbms.DbmsSystemName);

        var physicalTypeIds = command.Tables
            .SelectMany(t => t.Attributes)
            .Select(a => PhysicalTypeId.Parse(a.PhysicalTypeId))
            .Distinct()
            .ToList();

        var physicalTypes = await physicalTypeRepository.GetByIdsWithParametersAsync(physicalTypeIds, cancellationToken);

        var physicalTypesDict = physicalTypes.ToDictionary(pt => pt.Id);

        var sqlBuilder = new StringBuilder();
        var attributeLookup = BuildAttributeLookup(command.Tables);

        foreach (var table in command.Tables)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var columnDefinitions = new List<string>();
            foreach (var attr in table.Attributes.OrderBy(a => a.SortOrder))
            {
                var physId = PhysicalTypeId.Parse(attr.PhysicalTypeId);
                if (!physicalTypesDict.TryGetValue(physId, out var physicalType))
                {
                    throw new InvalidOperationException($"PhysicalType with ID '{attr.PhysicalTypeId}' not found in database.");
                }

                var resolvedType = typeResolver.Resolve(
                    physicalType,
                    physicalType.ParameterDefinitions.ToList(),
                    attr.AttributeParameterValues);

                var columnDefinition = dialect.BuildColumnDefinition(
                    attr.AttributeName,
                    resolvedType,
                    attr.IsRequired,
                    attr.IsPrimaryKey);

                columnDefinitions.Add($"    {columnDefinition}");
            }

            sqlBuilder.AppendLine(dialect.BuildCreateTableStatement(table.TableName, columnDefinitions));
            sqlBuilder.AppendLine();
        }

        foreach (var rel in command.Relationships)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!attributeLookup.TryGetValue(rel.SourceAttributeTempId, out var source))
            {
                throw new InvalidOperationException($"Source attribute with TempId '{rel.SourceAttributeTempId}' not found.");
            }

            if (!attributeLookup.TryGetValue(rel.TargetAttributeTempId, out var target))
            {
                throw new InvalidOperationException($"Target attribute with TempId '{rel.TargetAttributeTempId}' not found.");
            }

            var constraintName = string.IsNullOrWhiteSpace(rel.RelationshipName)
                ? $"fk_{source.TableName}_{target.TableName}_{Guid.NewGuid().ToString("N")[..6]}"
                : rel.RelationshipName;

            sqlBuilder.AppendLine(dialect.BuildForeignKeyStatement(
                source.TableName,
                constraintName,
                source.AttributeName,
                target.TableName,
                target.AttributeName));

            sqlBuilder.AppendLine();
        }

        return sqlBuilder.ToString();
    }

    private static Dictionary<string, (string TableName, string AttributeName)> BuildAttributeLookup(IReadOnlyList<CreateTableCommand> tables)
    {
        var lookup = new Dictionary<string, (string TableName, string AttributeName)>();

        foreach (var table in tables)
        {
            foreach (var attr in table.Attributes)
            {
                if (!lookup.TryAdd(attr.TempId, (table.TableName, attr.AttributeName)))
                {
                    throw new InvalidOperationException($"Duplicate TempId detected: {attr.TempId}. TempIds must be unique.");
                }
            }
        }

        return lookup;
    }
}
