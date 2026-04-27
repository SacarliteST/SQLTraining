using Microsoft.Extensions.DependencyInjection;
using SqlPenitrator.Application.Services;
using SqlPenitrator.Application.Services.Interface;

namespace SqlPenitrator.Application;

/// <summary>
/// Регистрирует сервисы
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Добавляет методы расширения для регистрации сущностей слоя Application
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services.AddTransient<ITemplateService, TemplateService>();
    }
}
