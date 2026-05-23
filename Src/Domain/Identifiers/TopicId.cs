using SqlTraining.Domain.Common;

namespace SqlTraining.Domain.Identifiers;

/// <summary>
/// Идентификатор темы (раздела) заданий.
/// </summary>
public sealed class TopicId : Identifier<TopicId>, IIdentifierDescription
{
    private TopicId(string value) : base(value) { }
    public static string EntityTypeName => "Тема";
    public static string Prefix => FormatPrefix("sql", "topic");
}
