using Microsoft.Extensions.Options;
using SqlTraining.Client.Configurations;
using SqlTraining.Contracts;
using SqlTraining.Contracts.Attempt;

namespace SqlTraining.Client.Attempt;

internal sealed class AttemptClient : BaseCrudClient<AttemptResponse, CreateAttemptRequest, UpdateAttemptRequest, string>, IAttemptClient {
    public AttemptClient(HttpClient http, IOptions<TemplateClientOptions> opts) : base(http, opts.Value.ServerUrl) { }
    protected override Uri BaseUrl => new(BaseUri + ApiRoutes.Attempts.AttemptObjects);
    protected override Uri GetUriForId(string id) => new(BaseUri + ApiRoutes.Attempts.ForAttempt(id));
    protected override Uri GetUriForPagination(int offset, int limit) => new(BaseUri + ApiRoutes.Attempts.ForPagination(offset, limit));
}
