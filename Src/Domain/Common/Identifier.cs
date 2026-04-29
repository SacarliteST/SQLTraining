using System.Diagnostics.CodeAnalysis;

namespace SqlTraining.Domain.Common;

/// <summary>
/// Базовая реализация строго типизированного идентификатора сущности.
/// </summary>
/// <typeparam name="TId">Сам тип наследуемого идентификатора.</typeparam>
public abstract class Identifier<TId> : IIdentifier<TId>
    where TId : Identifier<TId>, IIdentifierDescription
{
    /// <remarks>
    /// Конструкторы всех наследников должны:
    /// - Быть private
    /// - Принимать в качестве параметра одно строковое значение
    /// - Передавать единственный параметр в базовый класс
    /// - Не предоставлять никаких возможностей указать параметр снаружи
    ///
    /// Они будут вызываться только из этого класса, больше ниоткуда.
    /// </remarks>
    protected Identifier(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Примитивное строковое значение идентификатора.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Возвращает строковое представление идентификатора.
    /// </summary>
    /// <returns>Значение идентификатора в виде строки.</returns>
    public override string ToString() => Value;

    /// <summary>
    /// Сгенерировать новый уникальный идентификатор.
    /// </summary>
    /// <returns>Новый идентификатор сущности.</returns>
    public static TId New()
    {
        var newId = IdGenerator.NewId(TId.Prefix);
        return Parse(newId, null);
    }

    /// <summary>
    /// Разобрать строковое значение в строго типизированный идентификатор.
    /// </summary>
    /// <param name="text">Строка для разбора.</param>
    /// <returns>Экземпляр идентификатора.</returns>
    public static TId Parse(string? text) => Parse(text, null);

    /// <summary>
    /// Разобрать строковое значение в строго типизированный идентификатор с указанием провайдера формата.
    /// </summary>
    /// <param name="text">Строка для разбора.</param>
    /// <param name="provider">Провайдер форматирования.</param>
    /// <returns>Экземпляр идентификатора.</returns>
    /// <exception cref="FormatException">Выбрасывается, если строка имеет неверный формат.</exception>
    public static TId Parse(string? text, IFormatProvider? provider)
    {
        return TryParse(text, provider, out var id)
            ? id
            : throw new FormatException($"Неверный формат идентификатора для сущности «{TId.EntityTypeName}»: {text}");
    }

    /// <summary>
    /// Попытаться безопасно разобрать строку в идентификатор.
    /// </summary>
    /// <param name="text">Строка для разбора.</param>
    /// <param name="result">Экземпляр идентификатора в случае успеха.</param>
    /// <returns><c>True</c>, если разбор прошел успешно; иначе <c>False</c>.</returns>
    public static bool TryParse([NotNullWhen(true)] string? text, [NotNullWhen(true)][MaybeNullWhen(false)] out TId result)
        => TryParse(text, null, out result);

    /// <summary>
    /// Попытаться безопасно разобрать строку в идентификатор с указанием провайдера формата.
    /// </summary>
    /// <param name="text">Строка для разбора.</param>
    /// <param name="provider">Провайдер форматирования.</param>
    /// <param name="result">Экземпляр идентификатора в случае успеха.</param>
    /// <returns><c>True</c>, если разбор прошел успешно; иначе <c>False</c>.</returns>
    public static bool TryParse([NotNullWhen(true)] string? text, IFormatProvider? provider, [NotNullWhen(true)][MaybeNullWhen(false)] out TId result)
    {
        text = text?.Trim();

        if (String.IsNullOrWhiteSpace(text) || !text.StartsWith(TId.Prefix))
        {
            result = default;
            return false;
        }

        result = FastActivator.Create<string, TId>(text);
        return true;
    }

    /// <summary>
    /// Проверяет равенство с другим идентификатором.
    /// </summary>
    /// <param name="other">Идентификатор для сравнения.</param>
    /// <returns><c>True</c>, если идентификаторы равны.</returns>
    public bool Equals(TId? other)
    {
        if (ReferenceEquals(null, other))
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        return Value == other.Value;
    }

    /// <summary>
    /// Проверяет равенство с объектом.
    /// </summary>
    /// <param name="obj">Объект для сравнения.</param>
    /// <returns><c>True</c>, если объекты равны.</returns>
    public override bool Equals(object? obj) => Equals(obj as TId);

    /// <summary>
    /// Возвращает хэш-код идентификатора.
    /// </summary>
    /// <returns>Хэш-код.</returns>
    public override int GetHashCode() => Value.GetHashCode();

    /// <summary>
    /// Оператор проверки на равенство.
    /// </summary>
    /// <param name="left">Левый операнд.</param>
    /// <param name="right">Правый операнд.</param>
    /// <returns><c>True</c>, если идентификаторы равны.</returns>
    public static bool operator ==(Identifier<TId>? left, Identifier<TId>? right) => Equals(left, right);

    /// <summary>
    /// Оператор проверки на неравенство.
    /// </summary>
    /// <param name="left">Левый операнд.</param>
    /// <param name="right">Правый операнд.</param>
    /// <returns><c>True</c>, если идентификаторы не равны.</returns>
    public static bool operator !=(Identifier<TId>? left, Identifier<TId>? right) => !Equals(left, right);

    /// <summary>
    /// Сформировать приставку для идентификатора сущности
    /// </summary>
    /// <param name="serviceId">Сокращённое имя сервиса</param>
    /// <param name="entityType">Сокращённый тип сущности, использующий идентификатор</param>
    /// <returns>Сформированная приставка для идентификатора сущности</returns>
    protected static string FormatPrefix(string serviceId, string entityType)
    {
        return $"{serviceId}-{entityType}-";
    }

    /// <summary>
    /// Сформировать приставку для идентификатора сущности в модульном монолите
    /// </summary>
    /// <param name="serviceId">Сокращённое имя сервиса</param>
    /// <param name="module">Сокращённое имя модуля</param>
    /// <param name="entityType">Сокращённый тип сущности, использующий идентификатор</param>
    /// <returns>Сформированная приставка для идентификатора сущности</returns>
    protected static string FormatPrefix(string serviceId, string module, string entityType)
    {
        return $"{serviceId}-{module}-{entityType}-";
    }
}
