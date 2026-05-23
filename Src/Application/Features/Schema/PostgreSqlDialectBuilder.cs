using System.Text;
using SqlTraining.Application.Features.Schema.interfaces;

namespace SqlTraining.Application.Services;

public sealed class PostgreSqlDialectBuilder : ISqlDialectBuilder
{
    public string TargetDbmsSystemName => "postgresql";

    public string QuoteIdentifier(string identifier)
    {
        if (string.IsNullOrWhiteSpace(identifier))
        {
            throw new ArgumentException("Identifier cannot be null or empty.", nameof(identifier));
        }

        // Защита от закрытия кавычки и инъекции (например: id"; DROP TABLE users; --)
        return $"\"{identifier.Replace("\"", "\"\"")}\"";
    }

    public string BuildColumnDefinition(string columnName, string dataType, bool isRequired, bool isPrimaryKey)
    {
        var builder = new StringBuilder();

        builder.Append($"{QuoteIdentifier(columnName)} {dataType}");

        // В PostgreSQL PRIMARY KEY уже включает в себя семантику NOT NULL.
        // Защита от избыточного синтаксиса, который может вызвать предупреждения линтеров БД.
        if (isPrimaryKey)
        {
            builder.Append(" PRIMARY KEY");
        }
        else if (isRequired)
        {
            builder.Append(" NOT NULL");
        }
        // В PostgreSQL можно явно написать NULL, но по умолчанию колонки и так nullable,
        // так что ради чистоты скрипта оставляем пустным.

        return builder.ToString();
    }

    public string BuildCreateTableStatement(string tableName, IEnumerable<string> columnDefinitions)
    {
        var columnsSql = string.Join(",\n    ", columnDefinitions);
        return $"CREATE TABLE {QuoteIdentifier(tableName)} (\n    {columnsSql}\n);";
    }

    public string BuildForeignKeyStatement(string tableName, string constraintName, string sourceColumn, string targetTable, string targetColumn)
    {
        return $"ALTER TABLE {QuoteIdentifier(tableName)}\n" +
               $"ADD CONSTRAINT {QuoteIdentifier(constraintName)}\n" +
               $"FOREIGN KEY ({QuoteIdentifier(sourceColumn)})\n" +
               $"REFERENCES {QuoteIdentifier(targetTable)} ({QuoteIdentifier(targetColumn)});";
    }
}
