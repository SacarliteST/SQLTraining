using Microsoft.EntityFrameworkCore;

namespace SqlTraining.Data.Extension;

/// <summary>
///
/// </summary>
public static class QueryableExtension
{
    /// <summary>
    ///
    /// </summary>
    /// <param name="source"></param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="TSource"></typeparam>
    /// <returns></returns>
    public static async Task<IReadOnlyList<TSource>> ToReadOnlyListAsync<TSource>(
        this IQueryable<TSource> source,
        CancellationToken cancellationToken)
    {
        return await source.ToListAsync(cancellationToken).ConfigureAwait(false);
    }
}
