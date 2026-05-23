using SqlTraining.Domain.Common;

namespace SqlTraining.Domain.Identifiers;

/// <summary>
/// Идентификатор строки данных (EAV-якорь).
/// </summary>
public sealed class DataRecordId : Identifier<DataRecordId>, IIdentifierDescription
{
    private DataRecordId(string value) : base(value) { }
    public static string EntityTypeName => "Строка данных";
    public static string Prefix => FormatPrefix("sql", "data-record");
}
