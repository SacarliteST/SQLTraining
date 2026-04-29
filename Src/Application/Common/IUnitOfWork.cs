namespace SqlTraining.Application.Common;

public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Сохраняет все изменения, сделанные в рамках текущего контекста, в базу данных.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Откатывает изменения (опционально, так как DbContext делает это автоматически при ошибке).
    /// </summary>
    Task RollbackAsync(CancellationToken cancellationToken = default);
}
