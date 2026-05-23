using SqlTraining.Domain.Common;

namespace SqlTraining.Domain.Identifiers;

/// <summary>
/// Идентификатор СУБД в справочнике.
/// </summary>
public sealed class DbmsDictionaryId : Identifier<DbmsDictionaryId>, IIdentifierDescription
{
    private DbmsDictionaryId(string value) : base(value) { }

    /// <inheritdoc />
    public static string EntityTypeName => "Справочник СУБД";

    /// <inheritdoc />
    public static string Prefix => FormatPrefix("sql", "dbms");
}
