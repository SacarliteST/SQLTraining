using Microsoft.Extensions.Options;
using SqlTraining.Client.Configurations;
using SqlTraining.Contracts;
using SqlTraining.Contracts.TargetDb;

namespace SqlTraining.Client.TargetDb;

internal sealed class TargetDbClient : BaseCrudClient<TargetDbResponse, CreateTargetDbRequest, UpdateTargetDbRequest, string>, ITargetDbClient {
    public TargetDbClient(HttpClient http, IOptions<TemplateClientOptions> opts) : base(http, opts.Value.ServerUrl) { }
    protected override Uri BaseUrl => new(BaseUri + ApiRoutes.TargetDbs.TargetDbObjects);
    protected override Uri GetUriForId(string id) => new(BaseUri + ApiRoutes.TargetDbs.ForTargetDb(id));
    protected override Uri GetUriForPagination(int offset, int limit) => new(BaseUri + ApiRoutes.TargetDbs.ForPagination(offset, limit));
}
