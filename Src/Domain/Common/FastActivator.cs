using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;

namespace SqlTraining.Domain.Common;

/// <summary>
/// Быстрый создатель экземпляров по типу с использованием кэширования.
/// </summary>
/// <remarks>
/// В отличие от <see cref="Activator"/>, данный класс использует деревья выражений (Expressions),
/// что позволяет ему выполнять создание экземпляров значительно быстрее.
/// </remarks>
public sealed class FastActivator
{
    /// <summary>
    /// Кэш фабрик для необобщённых типов.
    /// </summary>
    private static readonly ConcurrentDictionary<Type, Func<object>> FactoryCache = new();

    /// <summary>
    /// Создать экземпляр типа с использованием конструктора по умолчанию.
    /// </summary>
    /// <typeparam name="T">Тип создаваемого экземпляра.</typeparam>
    /// <returns>Созданный экземпляр типа.</returns>
    public static T Create<T>() => GenericFactoryCache<T>.CreateInstance();

    /// <summary>
    /// Создать экземпляр типа, требующий в конструкторе один параметр.
    /// </summary>
    /// <typeparam name="TParam">Тип параметра для конструктора.</typeparam>
    /// <typeparam name="T">Тип создаваемого экземпляра.</typeparam>
    /// <param name="parameter">Значение параметра, передаваемого в конструктор.</param>
    /// <returns>Созданный экземпляр типа.</returns>
    public static T Create<TParam, T>(TParam parameter) => GenericFactoryCache<TParam, T>.CreateInstance(parameter);

    /// <summary>
    /// Создать экземпляр типа через рефлексию с кэшированием (возвращает object).
    /// </summary>
    /// <param name="instanceType">Тип создаваемого экземпляра.</param>
    /// <returns>Созданный экземпляр типа.</returns>
    public static object Create(Type instanceType)
    {
        var factory = FactoryCache.GetOrAdd(instanceType, BuildFactory);
        return factory();
    }

    /// <summary>
    /// Построить фабрику по созданию типов (конструктор по умолчанию).
    /// </summary>
    /// <typeparam name="T">Тип возвращаемого экземпляра.</typeparam>
    /// <param name="instanceType">Тип создаваемого экземпляра.</param>
    /// <returns>Фабрика, создающая экземпляры типов.</returns>
    public static Func<T> BuildFactory<T>(Type instanceType)
    {
        var constructorExpression = Expression.New(instanceType);
        var lambdaExpression = Expression.Lambda<Func<T>>(constructorExpression);
        return lambdaExpression.Compile();
    }

    /// <summary>
    /// Построить фабрику по созданию типов, требующих в конструкторе один параметр.
    /// </summary>
    /// <typeparam name="TParam">Тип параметра для конструктора.</typeparam>
    /// <typeparam name="T">Тип возвращаемого экземпляра.</typeparam>
    /// <param name="instanceType">Тип создаваемого экземпляра.</param>
    /// <returns>Фабрика, создающая экземпляры типов с одним параметром.</returns>
    public static Func<TParam, T> BuildFactory<TParam, T>(Type instanceType)
    {
        static bool HasSingleParameter<TParam1>(ConstructorInfo ctor)
        {
            var parameters = ctor.GetParameters();
            return parameters.Length == 1 && parameters[0].ParameterType.IsAssignableFrom(typeof(TParam1));
        }

        var constructor = instanceType
            .GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .SingleOrDefault(HasSingleParameter<TParam>)
            ?? throw new InvalidOperationException($"Can't find suitable constructor: {instanceType}({typeof(TParam)})");

        var parameterExpressions = constructor
            .GetParameters()
            .Select(parameter => Expression.Parameter(parameter.ParameterType, parameter.Name))
            .ToArray();

        var constructorExpression = Expression.New(constructor, parameterExpressions.ToArray<Expression>());
        var lambdaExpression = Expression.Lambda(constructorExpression, parameterExpressions);
        var lambda = lambdaExpression.Compile();
        return (Func<TParam, T>)lambda;
    }

    /// <summary>
    /// Построить фабрику по созданию типов, возвращающую <see cref="Object"/>.
    /// </summary>
    /// <param name="instanceType">Тип создаваемого экземпляра.</param>
    /// <returns>Фабрика, создающая экземпляры типов.</returns>
    private static Func<object> BuildFactory(Type instanceType) => BuildFactory<object>(instanceType);

    /// <summary>
    /// Кэш фабрик для обобщённых типов (конструктор по умолчанию).
    /// </summary>
    private static class GenericFactoryCache<T>
    {
        public static readonly Func<T> CreateInstance = BuildFactory<T>(typeof(T));
    }

    /// <summary>
    /// Кэш фабрик для обобщённых типов, требующих в конструкторе один параметр.
    /// </summary>
    private static class GenericFactoryCache<TParam, T>
    {
        public static readonly Func<TParam, T> CreateInstance = BuildFactory<TParam, T>(typeof(T));
    }
}
