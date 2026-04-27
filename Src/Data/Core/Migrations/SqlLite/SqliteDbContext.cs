using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SqlPenitrator.Data.Core.Configurations;

namespace SqlPenitrator.Data.Core.Migrations.SqlLite;

internal sealed class SqliteDbContext : SqlTrainingDbContext
{
    public SqliteDbContext(IOptions<ConnectionOptions> options) : base(options) { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (Options.ConnectionString is null)
        {
            throw new InvalidOperationException("Не задана строка подключения к базе данных");
        }

        if (Options.DbProvider is not DbProvider.Sqlite)
        {
            throw new InvalidOperationException("Ожидается провайдер БД Sqlite");
        }

        optionsBuilder.UseSqlite(Options.ConnectionString);
    }
}
