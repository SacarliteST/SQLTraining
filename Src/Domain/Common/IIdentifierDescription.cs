namespace SqlTraining.Domain.Common;

/// <summary>
/// Описание идентификатора сущности
/// </summary>
public interface IIdentifierDescription
{
    /// <summary>
    /// Русскоязычное наименование сущности
    /// </summary>
    /// <remarks>
    /// Учитывается в пользовательских сообщениях, исключения, логах и т.д.
    /// </remarks>
    static abstract string EntityTypeName { get; }

    /// <summary>
    /// Приставка для идентификатора сущности
    /// </summary>
    /// <remarks>
    /// Свойство должно быть реализовано явно.
    /// Снаружи никто его использовать не должен.
    /// Для проверки валидности идентификатора воспользуйтесь
    /// Для формирования значения свойства в наследниках необходимо использовать
    /// методы <see cref="Identifier{TId}.FormatPrefix(String,String)"/>
    /// </remarks>
    static abstract string Prefix { get; }
}
