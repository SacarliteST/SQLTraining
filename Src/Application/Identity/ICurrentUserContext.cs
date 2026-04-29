using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.Identity;

/// <summary>
/// Предоставляет информацию о текущем авторизованном пользователе системы.
/// </summary>
public interface ICurrentUserContext
{
    /// <summary>
    /// Возвращает строго типизированный идентификатор текущего пользователя.
    /// </summary>
    /// <returns>Идентификатор пользователя <see cref="IdentityUserId"/>.</returns>
    /// <exception cref="System.UnauthorizedAccessException">Выбрасывается, если пользователь не авторизован.</exception>
    IdentityUserId GetCurrentUserId();
}
