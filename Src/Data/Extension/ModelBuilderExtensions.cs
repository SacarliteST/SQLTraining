using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SqlTraining.Domain.Common;
using System.Reflection;
using SqlTraining.Data.Converters;

namespace SqlTraining.Data.Extension;

internal static class ModelBuilderExtensions
{
    private const string IdPropertyName = nameof(IEntity<IIdentifier>.Id);

   public static void UseConventions(this ModelBuilder modelBuilder)
    {
        modelBuilder.UsePrimaryKeyConvention();
        modelBuilder.UseIdentifierConvention();
        modelBuilder.UseEnumConvention();
        modelBuilder.UseDateTimeOffsetToUtcConversion();
    }

    private static void UsePrimaryKeyConvention(this ModelBuilder modelBuilder)
    {
        var entities = modelBuilder.Model.GetEntityTypes()
            .Where(e => e.BaseType is null && typeof(IIdentifier).IsAssignableFrom(e.FindProperty(IdPropertyName)?.ClrType))
            .ToList();

        foreach (var entity in entities)
        {
            var entityBuilder = modelBuilder.Entity(entity.Name);
            entityBuilder.HasKey(IdPropertyName);
            entityBuilder.Property(IdPropertyName).ValueGeneratedNever();
        }
    }

    private static void UseIdentifierConvention(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.ClrType.GetProperties())
            {
                var converter = ResolveCustomConverter(property);
                if (converter != null)
                {
                    modelBuilder.Entity(entityType.Name).Property(property.Name).HasConversion(converter);
                }
            }
        }
    }

    private static void UseEnumConvention(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.ClrType.GetProperties().Where(p => p.PropertyType.IsEnum || (Nullable.GetUnderlyingType(p.PropertyType)?.IsEnum ?? false)))
            {
                modelBuilder.Entity(entityType.Name).Property(property.Name).HasConversion<string>();
            }
        }
    }

    private static void UseDateTimeOffsetToUtcConversion(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var properties = entityType.ClrType.GetProperties()
                .Where(p => p.PropertyType == typeof(DateTimeOffset) || p.PropertyType == typeof(DateTimeOffset?));

            foreach (var property in properties)
            {
                ValueConverter converter = property.PropertyType == typeof(DateTimeOffset)
                    ? new DateTimeOffsetToUtcConvention()
                    : new NullableDateTimeOffsetToUtcConvention();

                modelBuilder.Entity(entityType.Name).Property(property.Name).HasConversion(converter);
            }
        }
    }

    private static ValueConverter? ResolveCustomConverter(PropertyInfo property)
    {
        var type = property.PropertyType;
        var isNullable = type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
        var innerType = isNullable ? type.GetGenericArguments()[0] : type;

        if (!typeof(IIdentifier).IsAssignableFrom(innerType))
        {
            return null;
        }

        if (isNullable)
        {
            var converterType = typeof(IdentifierNullableValueConverter<>).MakeGenericType(innerType);
            return (ValueConverter)Activator.CreateInstance(converterType)!;
        }
        else
        {
            var converterType = typeof(IdentifierValueConverter<>).MakeGenericType(innerType);
            return (ValueConverter)Activator.CreateInstance(converterType)!;
        }
    }
}
