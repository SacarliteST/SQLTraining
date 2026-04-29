using System.Runtime.CompilerServices;

namespace SqlTraining.Data.Extension;


/// <summary>
///
/// </summary>
public static class ObjectExtension
{
    /// <summary>
    ///
    /// </summary>
    /// <param name="value"></param>
    /// <param name="paramName"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public static T Required<T>(this T? value, [CallerArgumentExpression("value")] string? paramName = default)
        where T : class
        => value ?? throw new ArgumentNullException(paramName);

    /// <summary>
    ///
    /// </summary>
    /// <param name="value"></param>
    /// <param name="paramName"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public static T Required<T>(this T? value, [CallerArgumentExpression("value")] string? paramName = default)
        where T : struct
        => value ?? throw new ArgumentNullException(paramName);

    /// <summary>
    ///
    /// </summary>
    /// <param name="value"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static Task<T> AsTask<T>(this T value) => Task.FromResult(value);

    /// <summary>
    ///
    /// </summary>
    /// <param name="source"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static IEnumerable<T> WhereNotNull<T>(this IEnumerable<T?> source)
        where T : class
    {
        return
            from item in source
            where item != null
            select item;
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="source"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static IEnumerable<T> WhereNotNull<T>(this IEnumerable<T?> source)
        where T : struct
    {
        return
            from item in source
            where item != null
            select item.Value;
    }
}
