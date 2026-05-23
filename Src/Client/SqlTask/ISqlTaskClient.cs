using SqlTraining.Contracts.SqlTask;

namespace SqlTraining.Client.SqlTask;

/// <summary> Клиент для управления заданиями интеллектуального SQL-тренажера. </summary>
public interface ISqlTaskClient : IBaseCrudClient<SqlTaskResponse, CreateSqlTaskRequest, UpdateSqlTaskRequest, string> { }
