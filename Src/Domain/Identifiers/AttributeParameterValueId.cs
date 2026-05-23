using SqlTraining.Domain.Common;

namespace SqlTraining.Domain.Identifiers;

/// <summary>
/// Идентификатор значения параметра для конкретного атрибута.
/// </summary>
public sealed class AttributeParameterValueId : Identifier<AttributeParameterValueId>, IIdentifierDescription
{
    private AttributeParameterValueId(string value) : base(value) { }
    public static string EntityTypeName => "Значение параметра атрибута";
    public static string Prefix => FormatPrefix("sql", "attr-param-val");
}
