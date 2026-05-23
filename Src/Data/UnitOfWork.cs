using Microsoft.EntityFrameworkCore;
using SqlTraining.Application.Common;

namespace SqlTraining.Data;

internal class UnitOfWork<TContext> : IUnitOfWork
    where TContext : DbContext
{
    private readonly TContext context;

    public UnitOfWork(TContext context)
    {
        this.context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await context.SaveChangesAsync(cancellationToken);
    }

    public Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        context.ChangeTracker.Entries()
            .ToList()
            .ForEach(x => x.State = EntityState.Detached);

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        context.Dispose();
    }
}
