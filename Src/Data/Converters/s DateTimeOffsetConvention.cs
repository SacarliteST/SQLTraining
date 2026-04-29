using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace SqlTraining.Data.Converters;

internal class DateTimeOffsetToUtcConvention : ValueConverter<DateTimeOffset, DateTimeOffset>
{
    public DateTimeOffsetToUtcConvention() : base(d => d.UtcDateTime, d => d) { }
}

internal class NullableDateTimeOffsetToUtcConvention : ValueConverter<DateTimeOffset?, DateTimeOffset?>
{
    public NullableDateTimeOffsetToUtcConvention() : base(d => d.HasValue ? d.Value.UtcDateTime : null, d => d) { }
}
