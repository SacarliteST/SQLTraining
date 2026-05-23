using SqlTraining.Domain.Common;

namespace SqlTraining.Domain.Identifiers;

/// <summary>
/// Идентификатор задания SQL-тренажера.
/// </summary>
public sealed class SqlTaskId : Identifier<SqlTaskId>, IIdentifierDescription
{
    private SqlTaskId(string value) : base(value) { }

    /// <inheritdoc />
    public static string EntityTypeName => "Задание";

    /// <inheritdoc />
    public static string Prefix => FormatPrefix("sql", "task");
}
