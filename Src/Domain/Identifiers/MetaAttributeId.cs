using SqlTraining.Domain.Common;

namespace SqlTraining.Domain.Identifiers;

/// <summary>
/// Идентификатор мета-атрибута (колонки).
/// </summary>
public sealed class MetaAttributeId : Identifier<MetaAttributeId>, IIdentifierDescription
{
    private MetaAttributeId(string value) : base(value) { }
    public static string EntityTypeName => "Мета-атрибут";
    public static string Prefix => FormatPrefix("sql", "meta-attr");
}
