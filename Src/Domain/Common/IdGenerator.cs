namespace SqlTraining.Domain.Common;

/// <summary>
/// Генератор уникальных строковых идентификаторов на базе Guid и Base64Url.
/// </summary>
public static class IdGenerator
{
    private const char PrefixSeparator = '-';

    /// <summary>
    /// Генерирует новый уникальный идентификатор, объединяя указанный префикс и сгенерированную уникальную часть.
    /// </summary>
    /// <param name="prefix">Строковый префикс (например, "user" или "task").</param>
    /// <returns>Уникальная строка идентификатора.</returns>
    public static string NewId(string prefix)
    {
        if (!prefix.EndsWith(PrefixSeparator))
        {
            prefix += PrefixSeparator;
        }

        var uniq = NewId();
        return prefix + uniq;
    }

    /// <summary>
    /// Генерирует уникальную часть идентификатора на основе Guid, закодированного в Base64Url.
    /// </summary>
    private static string NewId()
    {
        var uniq = Guid.NewGuid();
        var encoded = Base64UrlEncoder.Encode(uniq.ToByteArray());
        return encoded;
    }
}
