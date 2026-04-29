using SqlTraining.Domain.Common;

namespace SqlTraining.Domain.Identifiers;

/// <summary>
/// Идентификатор определения параметра для физического типа.
/// </summary>
public sealed class ParameterDefinitionId : Identifier<ParameterDefinitionId>, IIdentifierDescription
{
    private ParameterDefinitionId(string value) : base(value) { }
    public static string EntityTypeName => "Определение параметра";
    public static string Prefix => FormatPrefix("sql", "param-def");
}
