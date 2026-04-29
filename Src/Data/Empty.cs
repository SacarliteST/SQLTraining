using System.Collections.ObjectModel;

namespace SqlTraining.Data;

/// <summary>
///
/// </summary>
public static class Empty
{
    /// <summary>
    ///
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static IReadOnlyList<T> List<T>() => Array.Empty<T>();

    /// <summary>
    ///
    /// </summary>
    /// <typeparam name="TKey"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <returns></returns>
    public static IReadOnlyDictionary<TKey, TValue> Dictionary<TKey, TValue>()
        where TKey : notnull
        => EmptyDictionary<TKey, TValue>.Instance;

    private static class EmptyDictionary<TKey, TValue>
        where TKey : notnull
    {
        public static readonly IReadOnlyDictionary<TKey, TValue> Instance = new ReadOnlyDictionary<TKey, TValue>(new Dictionary<TKey, TValue>(0));
    }
}
