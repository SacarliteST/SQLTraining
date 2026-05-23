namespace SqlTraining.Application.Common.Exceptions;

/// <summary>
/// Исключение, выбрасываемое при попытке обращения к сущности, которая не существует в системе.
/// </summary>
/// <remarks>
/// Данное исключение используется в слое Application и перехватывается в Web-слое
/// для возврата клиенту ошибки с кодом 404 (Not Found).
/// </remarks>
public sealed class EntityNotFoundException : Exception
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="EntityNotFoundException"/> с сообщением по умолчанию.
    /// </summary>
    public EntityNotFoundException()
        : base("Запрошенная сущность не найдена.")
    {
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="EntityNotFoundException"/> с указанным сообщением об ошибке.
    /// </summary>
    /// <param name="message">Сообщение, описывающее ошибку (например, с указанием типа и идентификатора сущности).</param>
    public EntityNotFoundException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="EntityNotFoundException"/> с указанным сообщением
    /// и ссылкой на внутреннее исключение, ставшее причиной данного исключения.
    /// </summary>
    /// <param name="message">Сообщение об ошибке.</param>
    /// <param name="innerException">Внутреннее исключение.</param>
    public EntityNotFoundException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
