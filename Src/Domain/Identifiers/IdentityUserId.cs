using SqlTraining.Domain.Common;

namespace SqlTraining.Domain.Identifiers;

//
/// <summary>
/// Идентификатор пользователя (из Identity)
/// </summary>
public sealed class IdentityUserId :  Identifier<IdentityUserId>
    , IIdentifierDescription
{
    private IdentityUserId(string value)
        : base(value)
    { }

    public static string EntityTypeName => "Пользователь";

    public static string Prefix => String.Empty;
}
