using SqlTraining.Domain.Common;

namespace SqlTraining.Domain.Identifiers;

/// <summary>
/// Идентификатор связи между мета-атрибутами.
/// </summary>
public sealed class MetaRelationshipId : Identifier<MetaRelationshipId>, IIdentifierDescription
{
    private MetaRelationshipId(string value) : base(value) { }
    public static string EntityTypeName => "Связь атрибутов";
    public static string Prefix => FormatPrefix("sql", "meta-rel");
}
