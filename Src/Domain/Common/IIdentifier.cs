using System.Diagnostics.CodeAnalysis;

namespace SqlTraining.Domain.Common;

/// <summary>
/// Идентификатор сущности
/// </summary>
public interface IIdentifier
{
    /// <summary>
    /// Примитивное значение идентификатора
    /// </summary>
    string Value { get; }
}

/// <summary>
/// Типизированный идентификатор сущности
/// </summary>
/// <typeparam name="TId">Тип идентификатора</typeparam>
public interface IIdentifier<TId> : IIdentifier, IEquatable<TId>
    , IParsable<TId>
    where TId : IIdentifier<TId>
{
    /// <summary>
    /// Разобрать строку
    /// </summary>
    /// <param name="text">Примитивное значение идентификатора</param>
    /// <returns>Идентификатор в случае успеха или исключение, если разбор не получился</returns>
    static abstract TId Parse(string? text);

    /// <summary>
    /// Попытаться разобрать строку
    /// </summary>
    /// <param name="text">Примитивное значение идентификатора</param>
    /// <param name="result">Идентификатор, в случае успеха</param>
    /// <returns><c>True</c> в случае успеха, иначе <c>False</c></returns>
    static abstract bool TryParse([NotNullWhen(true)] string? text, [NotNullWhen(true)][MaybeNullWhen(false)] out TId result);
}
