using Microsoft.Extensions.DependencyInjection;
using SqlTraining.Client.AbstractType;
using SqlTraining.Client.Attempt;
using SqlTraining.Client.AttributeParameterValue;
using SqlTraining.Client.CellValue;
using SqlTraining.Client.Configurations;
using SqlTraining.Client.DataRecord;
using SqlTraining.Client.DbmsDictionary;
using SqlTraining.Client.MetaAttribute;
using SqlTraining.Client.MetaRelationship;
using SqlTraining.Client.MetaTable;
using SqlTraining.Client.ParameterDefinition;
using SqlTraining.Client.PhysicalType;
using SqlTraining.Client.SqlQuery;
using SqlTraining.Client.SqlTask;
using SqlTraining.Client.TargetDb;
using SqlTraining.Client.Topic;

namespace SqlTraining.Client;

/// <summary>
/// Добавляет методы расширения для регистрации клиентов
/// </summary>
public static class ServiceCollectionExtensions
{
   /// <summary>
    /// Регистрация компонентов и HTTP-клиентов
    /// </summary>
    public static IServiceCollection AddClient(
        this IServiceCollection services,
        Action<TemplateClientOptions>? configureOptions = null)
    {
        services
            .AddOptions<TemplateClientOptions>()
            .BindConfiguration(TemplateClientOptions.OptionsKey)
            .Configure(configureOptions ?? (_ => { }));

        // Регистрируем хендлер обработки ошибок (глобально для всех HttpClient)
        services.AddTransient<ErrorDelegatingHandler>();

        // Массовая регистрация всех клиентов с перехватом ошибок
        services.AddHttpClient<IAbstractTypeClient, AbstractTypeClient>().AddHttpMessageHandler<ErrorDelegatingHandler>();
        services.AddHttpClient<IAttemptClient, AttemptClient>().AddHttpMessageHandler<ErrorDelegatingHandler>();
        services.AddHttpClient<IAttributeParameterValueClient, AttributeParameterValueClient>().AddHttpMessageHandler<ErrorDelegatingHandler>();
        services.AddHttpClient<ICellValueClient, CellValueClient>().AddHttpMessageHandler<ErrorDelegatingHandler>();
        services.AddHttpClient<IDataRecordClient, DataRecordClient>().AddHttpMessageHandler<ErrorDelegatingHandler>();
        services.AddHttpClient<IDbmsDictionaryClient, DbmsDictionaryClient>().AddHttpMessageHandler<ErrorDelegatingHandler>();
        services.AddHttpClient<IMetaAttributeClient, MetaAttributeClient>().AddHttpMessageHandler<ErrorDelegatingHandler>();
        services.AddHttpClient<IMetaRelationshipClient, MetaRelationshipClient>().AddHttpMessageHandler<ErrorDelegatingHandler>();
        services.AddHttpClient<IMetaTableClient, MetaTableClient>().AddHttpMessageHandler<ErrorDelegatingHandler>();
        services.AddHttpClient<IParameterDefinitionClient, ParameterDefinitionClient>().AddHttpMessageHandler<ErrorDelegatingHandler>();
        services.AddHttpClient<IPhysicalTypeClient, PhysicalTypeClient>().AddHttpMessageHandler<ErrorDelegatingHandler>();
        services.AddHttpClient<ISqlQueryClient, SqlQueryClient>().AddHttpMessageHandler<ErrorDelegatingHandler>();
        services.AddHttpClient<ISqlTaskClient, SqlTaskClient>().AddHttpMessageHandler<ErrorDelegatingHandler>();
        services.AddHttpClient<ITargetDbClient, TargetDbClient>().AddHttpMessageHandler<ErrorDelegatingHandler>();
        services.AddHttpClient<ITopicClient, TopicClient>().AddHttpMessageHandler<ErrorDelegatingHandler>();
        services.AddTransient<SqlTrainingApiClient>();
        return services;
    }
}
