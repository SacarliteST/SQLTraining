using SqlTraining.Domain.Common;

namespace SqlTraining.Domain.Identifiers;

/// <summary> Идентификатор попытки выполнения задания. </summary>
public sealed class AttemptId : Identifier<AttemptId>, IIdentifierDescription
{
    private AttemptId(string value) : base(value) { }
    public static string EntityTypeName => "Попытка";
    public static string Prefix => FormatPrefix("sql", "attempt");
}
