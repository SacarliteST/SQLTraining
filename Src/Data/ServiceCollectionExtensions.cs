using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SqlTraining.Application.Common;
using SqlTraining.Application.Identity;
using SqlTraining.Application.SqlTrening;
using SqlTraining.Data.Core;
using SqlTraining.Data.Core.Configurations;
using SqlTraining.Data.Core.Migrations;
using SqlTraining.Data.SqlTreining;

namespace SqlTraining.Data;

/// <summary>
/// Добавляет методы расширения для регистрации сущностей слоя Data
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Регистрация репозиториев
    /// </summary>
    public static IServiceCollection AddData(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ConnectionOptions>()
            .BindConfiguration(ConnectionOptions.OptionsKey);

        services.AddDbContext<SqlTrainingDbContext>();
        services.AddScoped<IMigrationManager, DatabaseMigrationManager>();

        services.AddScoped<IDbmsDictionaryRepository, DbmsDictionaryRepository>();
        services.AddScoped<IAbstractTypeRepository, AbstractTypeRepository>();
        services.AddScoped<IPhysicalTypeRepository, PhysicalTypeRepository>();
        services.AddScoped<ITypeMappingRepository, TypeMappingRepository>();
        services.AddScoped<IParameterDefinitionRepository, ParameterDefinitionRepository>();
        services.AddScoped<IAttemptRepository, AttemptRepository>();

        services.AddScoped<ITargetDbRepository, TargetDbRepository>();
        services.AddScoped<IMetaTableRepository, MetaTableRepository>();
        services.AddScoped<IMetaAttributeRepository, MetaAttributeRepository>();
        services.AddScoped<IMetaRelationshipRepository, MetaRelationshipRepository>();
        services.AddScoped<IAttributeParameterValueRepository, AttributeParameterValueRepository>();

        services.AddScoped<IDataRecordRepository, DataRecordRepository>();
        services.AddScoped<ICellValueRepository, CellValueRepository>();

        services.AddScoped<ITopicRepository, TopicRepository>();
        services.AddScoped<IReferenceQueryRepository, ReferenceQueryRepository>();
        services.AddScoped<ISqlTaskRepository, SqlTaskRepository>();

        services.AddScoped<IUnitOfWork, UnitOfWork<SqlTrainingDbContext>>();

        services.AddScoped<ICurrentUserContext, CurrentUserContext>();
        return services;
    }
}
