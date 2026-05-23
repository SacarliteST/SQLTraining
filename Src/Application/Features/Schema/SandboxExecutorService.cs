using System.Threading;
using System.Threading.Tasks;

namespace SqlTraining.Application.Services;

public interface ISqlSandboxService
{
    /// <summary>
    /// Проверяет DDL-скрипт в изолированном контейнере Docker.
    /// </summary>
    /// <param name="dbmsSystemName">Системное имя СУБД (например, "postgresql").</param>
    /// <param name="dockerImage">Docker-образ (например, "postgres:15-alpine").</param>
    /// <param name="ddlScript">SQL-скрипт для проверки.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Результат проверки (успех или ошибка).</returns>
    Task<SandboxExecutionResult> ValidateDdlScriptAsync(
        string dbmsSystemName,
        string dockerImage,
        string ddlScript,
        CancellationToken cancellationToken = default);
}

// Запись для возврата результата (успех или сообщение об ошибке)
public record SandboxExecutionResult(bool IsSuccess, string? ErrorMessage = null)
{
    public static SandboxExecutionResult Success() => new(true);
    public static SandboxExecutionResult Failure(string message) => new(false, message);
}
