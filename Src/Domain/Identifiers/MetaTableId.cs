using SqlTraining.Domain.Common;

namespace SqlTraining.Domain.Identifiers;

/// <summary>
/// Идентификатор мета-таблицы.
/// </summary>
public sealed class MetaTableId : Identifier<MetaTableId>, IIdentifierDescription
{
    private MetaTableId(string value) : base(value) { }
    public static string EntityTypeName => "Мета-таблица";
    public static string Prefix => FormatPrefix("sql", "meta-table");
}
