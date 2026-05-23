using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SqlTraining.Domain.Common;

namespace SqlTraining.Data.Converters;

internal class IdentifierNullableValueConverter<TId> : ValueConverter<TId?, string?>
    where TId : Identifier<TId>, IIdentifierDescription
{
    public IdentifierNullableValueConverter()
        : base(
            id => id == null ? null : id.Value,
            value => string.IsNullOrEmpty(value) ? null : Identifier<TId>.Parse(value, null))
    {
    }
}
