using System.Threading.Tasks;
using SqlTraining.Application.Services.Ddl;

namespace SqlTraining.Application.Services;

public interface IContainerFactory
{
    /// <summary>
    /// Создает и запускает изолированный контейнер для указанной СУБД.
    /// </summary>
    Task<ISandboxContainer> CreateContainerAsync(string dbmsSystemName, string dockerImage);
}

// Интерфейс, представляющий запущенный контейнер
public interface ISandboxContainer : System.IAsyncDisposable
{
    string ConnectionString { get; }
    IDbConnectionProvider ConnectionProvider { get; }
    Task StartAsync();
}
