using SqlTraining.Domain.Common;

namespace SqlTraining.Domain.Identifiers;

/// <summary>
/// Идентификатор абстрактного типа данных.
/// </summary>
public sealed class AbstractTypeId : Identifier<AbstractTypeId>, IIdentifierDescription
{
    private AbstractTypeId(string value) : base(value) { }
    public static string EntityTypeName => "Абстрактный тип";
    public static string Prefix => FormatPrefix("sql", "abstract-type");
}
