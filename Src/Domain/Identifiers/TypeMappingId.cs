using SqlTraining.Domain.Common;

namespace SqlTraining.Domain.Identifiers;

/// <summary>
/// Идентификатор маппинга типов.
/// </summary>
public sealed class TypeMappingId : Identifier<TypeMappingId>, IIdentifierDescription
{
    private TypeMappingId(string value) : base(value) { }
    public static string EntityTypeName => "Маппинг типов";
    public static string Prefix => FormatPrefix("sql", "typemapping");
}
