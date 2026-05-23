using SqlTraining.Domain.Common;

namespace SqlTraining.Domain.Identifiers;

/// <summary>
/// Идентификатор эталонного запроса.
/// </summary>
public sealed class SqlQueryId : Identifier<SqlQueryId>, IIdentifierDescription
{
    private SqlQueryId(string value) : base(value) { }

    /// <inheritdoc />
    public static string EntityTypeName => "Эталонный запрос";

    /// <inheritdoc />
    public static string Prefix => FormatPrefix("sql", "reference-query");
}
