using System.Data;
using Npgsql;

namespace SqlTraining.Application.Services.Ddl;

public interface IDbConnectionProvider
{
    /// <summary>
    /// Создает подключение к СУБД по строке подключения.
    /// </summary>
    IDbConnection CreateConnection(string connectionString);
}

public sealed class PostgreSqlConnectionProvider : IDbConnectionProvider
{
    public IDbConnection CreateConnection(string connectionString)
    {
        return new NpgsqlConnection(connectionString);
    }
}
