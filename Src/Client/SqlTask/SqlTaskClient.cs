using Microsoft.Extensions.Options;
using SqlTraining.Client.Configurations;
using SqlTraining.Contracts;
using SqlTraining.Contracts.SqlTask;

namespace SqlTraining.Client.SqlTask;

internal sealed class SqlTaskClient : BaseCrudClient<SqlTaskResponse, CreateSqlTaskRequest, UpdateSqlTaskRequest, string>, ISqlTaskClient {
    public SqlTaskClient(HttpClient http, IOptions<TemplateClientOptions> opts) : base(http, opts.Value.ServerUrl) { }
    protected override Uri BaseUrl => new(BaseUri + ApiRoutes.SqlTasks.Tasks);
    protected override Uri GetUriForId(string id) => new(BaseUri + ApiRoutes.SqlTasks.ForTask(id));
    protected override Uri GetUriForPagination(int offset, int limit) => new(BaseUri + ApiRoutes.SqlTasks.ForPagination(offset, limit));
}
