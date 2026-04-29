using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SqlTraining.Domain.Common;

namespace SqlTraining.Data.Converters;

/// <summary>
/// Универсальный конвертер для строго типизированных идентификаторов.
/// Преобразует объекты, реализующие <see cref="IIdentifier"/>, в строковое представление для БД и обратно.
/// </summary>
/// <typeparam name="TId">Тип строго типизированного идентификатора.</typeparam>
public class IdentifierValueConverter<TId> : ValueConverter<TId, string>
    where TId : Identifier<TId>, IIdentifierDescription
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="IdentifierValueConverter{TId}"/>.
    /// </summary>
    public IdentifierValueConverter()
        : base(
            id => id.Value,
            value => Identifier<TId>.Parse(value, null))
    {
    }
}
