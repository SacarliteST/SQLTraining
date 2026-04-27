using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SqlPenitrator.Data.Core.Configurations;
using SqlPenitrator.Domain;

namespace SqlPenitrator.Data.Core;

/// <summary>
/// Шаблон контекста базы данных
/// </summary>
internal class SqlTrainingDbContext : DbContext
{
    protected readonly ConnectionOptions Options;

    // Блок 1
    public DbSet<DbmsDictionary> DbmsDictionaries => Set<DbmsDictionary>();
    public DbSet<AbstractType> AbstractTypes => Set<AbstractType>();
    public DbSet<PhysicalType> PhysicalTypes => Set<PhysicalType>();
    public DbSet<TypeMapping> TypeMappings => Set<TypeMapping>();
    public DbSet<ParameterDefinition> ParameterDefinitions => Set<ParameterDefinition>();

    // Блок 2
    public DbSet<TargetDb> TargetDbs => Set<TargetDb>();
    public DbSet<MetaTable> MetaTables => Set<MetaTable>();
    public DbSet<MetaAttribute> MetaAttributes => Set<MetaAttribute>();
    public DbSet<MetaRelationship> MetaRelationships => Set<MetaRelationship>();
    public DbSet<AttributeParameterValue> AttributeParameterValues => Set<AttributeParameterValue>();

    // Блок 3
    public DbSet<DataRecord> DataRecords => Set<DataRecord>();
    public DbSet<CellValue> CellValues => Set<CellValue>();

    // Блок 4
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<ReferenceQuery> ReferenceQueries => Set<ReferenceQuery>();
    public DbSet<Task> Tasks => Set<Task>();

    public SqlTrainingDbContext(IOptions<ConnectionOptions> options)
    {
        Options = options.Value;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IDataMarkeredInterface).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (Options.ConnectionString is null)
        {
            throw new InvalidOperationException("Не задана строка подключения к базе данных");
        }

        switch (Options.DbProvider)
        {
            case DbProvider.Sqlite: optionsBuilder.UseSqlite(Options.ConnectionString); break;
            case DbProvider.PostgreSql: optionsBuilder.UseNpgsql(Options.ConnectionString); break;
            default: throw new InvalidOperationException("Неизвестный тип провайдера базы данных");
        }
    }
}
