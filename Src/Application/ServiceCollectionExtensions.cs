using Microsoft.Extensions.DependencyInjection;
using SqlTraining.Application.Features.DataBaseSpecification;
using SqlTraining.Application.Features.DataBaseSpecification.Interfaces;
using SqlTraining.Application.Features.Queries;
using SqlTraining.Application.Features.Queries.Interfaces;
using SqlTraining.Application.Features.Tasks;
using SqlTraining.Application.Features.Tasks.Interface;

namespace SqlTraining.Application;

/// <summary>
/// Класс расширений для регистрации зависимостей слоя Application.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Добавляет все основные сервисы бизнес-логики (Application Layer) в контейнер DI.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ISqlTaskService, SqlTaskService>();
        services.AddScoped<ITopicService, TopicService>();
        services.AddScoped<ITargetDbService, TargetDbService>();

        services.AddScoped<ISqlQueryService, SqlQueryService>();
        services.AddScoped<IAttemptService, AttemptService>();

        services.AddScoped<IMetaTableService, MetaTableService>();
        services.AddScoped<IMetaAttributeService, MetaAttributeService>();
        services.AddScoped<IMetaRelationshipService, MetaRelationshipService>();
        services.AddScoped<IDataRecordService, DataRecordService>();
        services.AddScoped<ICellValueService, CellValueService>();

        services.AddScoped<IDbmsDictionaryService, DbmsDictionaryService>();
        services.AddScoped<IAbstractTypeService, AbstractTypeService>();
        services.AddScoped<IPhysicalTypeService, PhysicalTypeService>();
        services.AddScoped<IParameterDefinitionService, ParameterDefinitionService>();
        services.AddScoped<IAttributeParameterValueService, AttributeParameterValueService>();

        return services;
    }
}
