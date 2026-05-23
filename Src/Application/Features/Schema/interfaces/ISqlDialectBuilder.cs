namespace SqlTraining.Application.Features.Schema.interfaces;

using System.Collections.Generic;

public interface ISqlDialectBuilder
{
    /// <summary>
    /// Системное имя СУБД (например, "postgresql"), для регистрации в фабрике.
    /// </summary>
    string TargetDbmsSystemName { get; }

    /// <summary>
    /// Экранирует идентификатор (название таблицы или колонки) для защиты от SQL Injection.
    /// </summary>
    string QuoteIdentifier(string identifier);

    /// <summary>
    /// Собирает строку описания одной колонки.
    /// </summary>
    string BuildColumnDefinition(string columnName, string dataType, bool isRequired, bool isPrimaryKey);

    /// <summary>
    /// Собирает итоговый скрипт создания таблицы.
    /// </summary>
    string BuildCreateTableStatement(string tableName, IEnumerable<string> columnDefinitions);

    /// <summary>
    /// Собирает скрипт добавления внешнего ключа.
    /// </summary>
    string BuildForeignKeyStatement(string tableName, string constraintName, string sourceColumn, string targetTable, string targetColumn);
}
