using SqlTraining.Contracts.SqlQuery;

namespace SqlTraining.Client.SqlQuery;

/// <summary> Клиент для управления эталонными SQL-запросами. </summary>
public interface ISqlQueryClient : IBaseCrudClient<SqlQueryResponse, CreateSqlQueryRequest, UpdateSqlQueryRequest, string> { }
