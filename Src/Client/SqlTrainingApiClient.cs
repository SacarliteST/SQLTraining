using Microsoft.Extensions.Options;
using SqlTraining.Client.AbstractType;
using SqlTraining.Client.Attempt;
using SqlTraining.Client.AttributeParameterValue;
using SqlTraining.Client.CellValue;
using SqlTraining.Client.Configurations;
using SqlTraining.Client.DataRecord;
using SqlTraining.Client.DbmsDictionary;
using SqlTraining.Client.MetaAttribute;
using SqlTraining.Client.MetaRelationship;
using SqlTraining.Client.MetaTable;
using SqlTraining.Client.ParameterDefinition;
using SqlTraining.Client.PhysicalType;
using SqlTraining.Client.SqlQuery;
using SqlTraining.Client.SqlTask;
using SqlTraining.Client.TargetDb;
using SqlTraining.Client.Topic;

namespace SqlTraining.Client;

/// <summary>
/// Единая точка входа (Facade) для взаимодействия со всеми эндпоинтами API SQL-тренажера.
/// </summary>
public sealed class SqlTrainingApiClient
{
    /// <summary>
    /// Клиент для работы с абстрактными типами данных.
    /// </summary>
    public IAbstractTypeClient AbstractTypes { get; }

    /// <summary>
    /// Клиент для взаимодействия с API попыток выполнения SQL-заданий.
    /// </summary>
    public IAttemptClient Attempts { get; }

    /// <summary>
    /// Клиент для управления значениями параметров атрибутов.
    /// </summary>
    public IAttributeParameterValueClient AttributeParameterValues { get; }

    /// <summary>
    /// Клиент для работы со значениями ячеек (EAV модель).
    /// </summary>
    public ICellValueClient CellValues { get; }

    /// <summary>
    /// Клиент для управления строками данных (якорями EAV).
    /// </summary>
    public IDataRecordClient DataRecords { get; }

    /// <summary>
    /// Клиент для доступа к справочнику поддерживаемых СУБД.
    /// </summary>
    public IDbmsDictionaryClient DbmsDictionaries { get; }

    /// <summary>
    /// Клиент для управления метаданными колонок (атрибутов).
    /// </summary>
    public IMetaAttributeClient MetaAttributes { get; }

    /// <summary>
    /// Клиент для управления связями (внешними ключами) между мета-атрибутами.
    /// </summary>
    public IMetaRelationshipClient MetaRelationships { get; }

    /// <summary>
    /// Клиент для управления структурами мета-таблиц.
    /// </summary>
    public IMetaTableClient MetaTables { get; }

    /// <summary>
    /// Клиент для управления определениями параметров физических типов данных.
    /// </summary>
    public IParameterDefinitionClient ParameterDefinitions { get; }

    /// <summary>
    /// Клиент для работы с физическими типами данных СУБД.
    /// </summary>
    public IPhysicalTypeClient PhysicalTypes { get; }

    /// <summary>
    /// Клиент для управления эталонными SQL-запросами.
    /// </summary>
    public ISqlQueryClient SqlQueries { get; }

    /// <summary>
    /// Клиент для управления заданиями SQL-тренажера.
    /// </summary>
    public ISqlTaskClient SqlTasks { get; }

    /// <summary>
    /// Клиент для управления целевыми базами данных (песочницами).
    /// </summary>
    public ITargetDbClient TargetDbs { get; }

    /// <summary>
    /// Клиент для взаимодействия с тематическими разделами заданий.
    /// </summary>
    public ITopicClient Topics { get; }

    /// <summary>
    /// Инициализирует единый API клиент через внедрение зависимостей.
    /// </summary>
    public SqlTrainingApiClient(
        IAbstractTypeClient abstractTypes,
        IAttemptClient attempts,
        IAttributeParameterValueClient attributeParameterValues,
        ICellValueClient cellValues,
        IDataRecordClient dataRecords,
        IDbmsDictionaryClient dbmsDictionaries,
        IMetaAttributeClient metaAttributes,
        IMetaRelationshipClient metaRelationships,
        IMetaTableClient metaTables,
        IParameterDefinitionClient parameterDefinitions,
        IPhysicalTypeClient physicalTypes,
        ISqlQueryClient sqlQueries,
        ISqlTaskClient sqlTasks,
        ITargetDbClient targetDbs,
        ITopicClient topics)
    {
        AbstractTypes = abstractTypes;
        Attempts = attempts;
        AttributeParameterValues = attributeParameterValues;
        CellValues = cellValues;
        DataRecords = dataRecords;
        DbmsDictionaries = dbmsDictionaries;
        MetaAttributes = metaAttributes;
        MetaRelationships = metaRelationships;
        MetaTables = metaTables;
        ParameterDefinitions = parameterDefinitions;
        PhysicalTypes = physicalTypes;
        SqlQueries = sqlQueries;
        SqlTasks = sqlTasks;
        TargetDbs = targetDbs;
        Topics = topics;
    }
}
