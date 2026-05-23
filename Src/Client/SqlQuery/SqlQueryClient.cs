using Microsoft.Extensions.Options;
using SqlTraining.Client.Configurations;
using SqlTraining.Contracts;
using SqlTraining.Contracts.SqlQuery;

namespace SqlTraining.Client.SqlQuery;

internal sealed class SqlQueryClient : BaseCrudClient<SqlQueryResponse, CreateSqlQueryRequest, UpdateSqlQueryRequest, string>, ISqlQueryClient {
    public SqlQueryClient(HttpClient http, IOptions<TemplateClientOptions> opts) : base(http, opts.Value.ServerUrl) { }
    protected override Uri BaseUrl => new(BaseUri + ApiRoutes.SqlQueries.Queries);
    protected override Uri GetUriForId(string id) => new(BaseUri + ApiRoutes.SqlQueries.ForQuery(id));
    protected override Uri GetUriForPagination(int offset, int limit) => new(BaseUri + ApiRoutes.SqlQueries.ForPagination(offset, limit));
}
