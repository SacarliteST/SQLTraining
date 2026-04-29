using SqlTraining.Domain.Common;

namespace SqlTraining.Domain.Identifiers;

/// <summary>
/// Идентификатор физического типа данных.
/// </summary>
public sealed class PhysicalTypeId : Identifier<PhysicalTypeId>, IIdentifierDescription
{
    private PhysicalTypeId(string value) : base(value) { }
    public static string EntityTypeName => "Физический тип";
    public static string Prefix => FormatPrefix("sql", "physical-type");
}
