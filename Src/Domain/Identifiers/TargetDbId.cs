using SqlTraining.Domain.Common;

namespace SqlTraining.Domain.Identifiers;

/// <summary>
/// Идентификатор целевой базы данных (песочницы).
/// </summary>
public sealed class TargetDbId : Identifier<TargetDbId>, IIdentifierDescription
{
    private TargetDbId(string value) : base(value) { }

    /// <inheritdoc />
    public static string EntityTypeName => "Целевая БД";

    /// <inheritdoc />
    public static string Prefix => FormatPrefix("sql", "target-db");
}
