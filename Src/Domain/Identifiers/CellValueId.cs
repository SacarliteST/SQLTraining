using SqlTraining.Domain.Common;

namespace SqlTraining.Domain.Identifiers;

/// <summary>
/// Идентификатор значения конкретной ячейки данных (EAV).
/// </summary>
public sealed class CellValueId : Identifier<CellValueId>, IIdentifierDescription
{
    private CellValueId(string value) : base(value) { }
    public static string EntityTypeName => "Значение ячейки";
    public static string Prefix => FormatPrefix("sql", "cell-value");
}
