using SqlTraining.Application.Identity;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Data;

/// <summary>
///
/// </summary>
public class CurrentUserContext: ICurrentUserContext
{
    /// <summary>
    ///
    /// </summary>
    /// <returns></returns>
    public IdentityUserId GetCurrentUserId()
    {
        return IdentityUserId.New();
    }
}
