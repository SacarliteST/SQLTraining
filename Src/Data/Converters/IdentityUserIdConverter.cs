using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Data.Converters;

/// <summary>
/// Конвертер для преобразования IdentityUserId в строку базы данных и обратно.
/// </summary>
public class IdentityUserIdConverter : ValueConverter<IdentityUserId, string>
{
    /// <summary>
    ///
    /// </summary>
    public IdentityUserIdConverter()
        : base(
            id => id.Value,                                 // Как сохранить в БД
            value => IdentityUserId.Parse(value))           // Как прочитать из БД
    // Если метода Parse нет, используйте: value => new IdentityUserId(value)
    {
    }
}
