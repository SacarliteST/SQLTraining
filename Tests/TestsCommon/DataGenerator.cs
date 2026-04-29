using AutoFixture;
using SqlTraining.Contracts.AbstractType;
using SqlTraining.Contracts.Attempt;
using SqlTraining.Contracts.AttributeParameterValue;
using SqlTraining.Contracts.DbmsDictionary;
using SqlTraining.Contracts.MetaAttribute;
using SqlTraining.Contracts.MetaTable;
using SqlTraining.Contracts.ParameterDefinition;
using SqlTraining.Contracts.PhysicalType;
using SqlTraining.Contracts.SqlQuery;
using SqlTraining.Contracts.SqlTask;
using SqlTraining.Contracts.TargetDb;
using SqlTraining.Contracts.Topic;
using SqlTraining.Domain;

namespace SqlTraining.TestsCommon;

public static class DataGenerator
{
    private static readonly IFixture AutoFixture = new Fixture();

    public static CreateOrUpdateAbstractTypeRequest GenerateValidCreateOrUpdateAbstractTypeRequest()
    {
        return new CreateOrUpdateAbstractTypeRequest
        {
            TypeName = string.Join("", AutoFixture.CreateMany<char>(20))
        };
    }

   public static CreateDbmsDictionaryRequest GenerateValidCreateDbmsDictionaryRequest()
    {
        return new CreateDbmsDictionaryRequest
        {
            DbmsName = "PostgreSQL " + AutoFixture.Create<int>(),
            DbmsSystemName = AutoFixture.Create<string>()
        };
    }

    public static CreateTargetDbRequest GenerateValidCreateTargetDbRequest(string dbmsId)
    {
        return new CreateTargetDbRequest
        {
            DbmsId = dbmsId,
            DbName = "db_" + AutoFixture.Create<string>(),
            Description = AutoFixture.Create<string>(),
            IsReadOnly = false
        };
    }

    public static CreateTopicRequest GenerateValidCreateTopicRequest(string? parentTopicId = null)
    {
        return new CreateTopicRequest
        {
            TopicName = AutoFixture.Create<string>(),
            ParentTopicId = parentTopicId
        };
    }

    public static CreateSqlQueryRequest GenerateValidCreateSqlQueryRequest()
    {
        return new CreateSqlQueryRequest
        {
            QueryText = "SELECT * FROM test;",
            StrictColumnOrder = true,
            StrictRowOrder = false
        };
    }

    public static CreateSqlTaskRequest GenerateValidCreateSqlTaskRequest(string targetDbId, string topicId, string sqlQueryId)
    {
        return new CreateSqlTaskRequest
        {
            TargetDbId = targetDbId,
            TopicId = topicId,
            SqlQueryId = sqlQueryId,
            TaskName = AutoFixture.Create<string>(),
            TaskText = AutoFixture.Create<string>(),
            DifficultyLevel = 1
        };
    }

    public static CreateAttemptRequest GenerateValidCreateAttemptRequest(string taskId, string queryId)
    {
        return new CreateAttemptRequest
        {
            IsSuccess = AutoFixture.Create<bool>(),
            StartAttempt = DateTimeOffset.UtcNow.AddMinutes(-30),
            EndAttempt = DateTimeOffset.UtcNow,
            TaskId = taskId,
            QueryId = queryId
        };
    }

    public static UpdateAttemptRequest GenerateValidUpdateAttemptRequest()
    {
        return new UpdateAttemptRequest
        {
            IsSuccess = AutoFixture.Create<bool>(),
            EndAttempt = DateTimeOffset.UtcNow.AddMinutes(5)
        };
    }

    public static CreateMetaTableRequest GenerateValidCreateMetaTableRequest(string targetDbId)
    {
        return new CreateMetaTableRequest
        {
            TargetDbId = targetDbId,
            TableName = "tbl_" + AutoFixture.Create<string>().Substring(0, 8),
            Description = "Тестовая таблица"
        };
    }

    public static CreateMetaAttributeRequest GenerateValidCreateMetaAttributeRequest(string tableId, string abstractTypeId)
    {
        return new CreateMetaAttributeRequest
        {
            MetaTableId = tableId,
            AbstractTypeId = abstractTypeId,
            AttributeName = "col_" + AutoFixture.Create<string>().Substring(0, 8),
            IsPrimaryKey = false,
            IsRequired = true,
            SortOrder = 1
        };
    }

    // --- ATTRIBUTE PARAMETER VALUE ---
    public static CreateAttributeParameterValueRequest GenerateValidCreateAttributeParameterValueRequest(string attributeId, string parameterId)
    {
        return new CreateAttributeParameterValueRequest
        {
            MetaAttributeId = attributeId,
            ParameterDefinitionId = parameterId,
            ParameterValue = "128"
        };
    }

    public static UpdateAttributeParameterValueRequest GenerateValidUpdateAttributeParameterValueRequest()
    {
        return new UpdateAttributeParameterValueRequest
        {
            ParameterValue = "256"
        };
    }

    public static CreatePhysicalTypeRequest GenerateValidCreatePhysicalTypeRequest(string dbmsId)
    {
        return new CreatePhysicalTypeRequest
        {
            DbmsId = dbmsId,
            TypeName = "VARCHAR_" + AutoFixture.Create<string>().Substring(0, 5),
        };
    }

    public static CreateParameterDefinitionRequest GenerateValidCreateParameterDefinitionRequest(string physicalTypeId)
    {
        return new CreateParameterDefinitionRequest
        {
            PhysicalTypeId = physicalTypeId,
            ParameterKey = "len_" + AutoFixture.Create<string>().Substring(0, 5),
            DisplayName = "Length",
            InputType = "number",
            DefaultValue = "255",
            SortOrder = 1,
            SqlFragment = "({value})",
            IsRequired = true
        };
    }

}
