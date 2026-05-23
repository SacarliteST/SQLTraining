using SqlTraining.Application.Features.Schema.interfaces;

namespace SqlTraining.Application.Services;

public interface ISqlDialectBuilderFactory
{
    ISqlDialectBuilder GetBuilder(string dbmsSystemName);
}

public sealed class SqlDialectBuilderFactory : ISqlDialectBuilderFactory
{
    private readonly IReadOnlyDictionary<string, ISqlDialectBuilder> builders;

    public SqlDialectBuilderFactory(IEnumerable<ISqlDialectBuilder> builders)
    {
        ArgumentNullException.ThrowIfNull(builders);

        // Используем OrdinalIgnoreCase, чтобы "PostgreSQL" и "postgresql" считались одинаковыми ключами.
        var dict = new Dictionary<string, ISqlDialectBuilder>(StringComparer.OrdinalIgnoreCase);

        foreach (var builder in builders)
        {
            if (!dict.TryAdd(builder.TargetDbmsSystemName, builder))
            {
                throw new InvalidOperationException(
                    $"Multiple dialect builders registered for DBMS: {builder.TargetDbmsSystemName}");
            }
        }

        this.builders = dict;
    }

    public ISqlDialectBuilder GetBuilder(string dbmsSystemName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dbmsSystemName);

        if (!builders.TryGetValue(dbmsSystemName, out var builder))
        {
            throw new NotSupportedException($"SQL Dialect builder for DBMS '{dbmsSystemName}' is not supported.");
        }

        return builder;
    }
}
