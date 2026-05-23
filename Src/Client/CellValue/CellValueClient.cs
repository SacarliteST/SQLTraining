using Microsoft.Extensions.Options;
using SqlTraining.Client.Configurations;
using SqlTraining.Contracts;
using SqlTraining.Contracts.CellValue;

namespace SqlTraining.Client.CellValue;

internal sealed class CellValueClient : BaseCrudClient<CellValueResponse, CreateCellValueRequest, UpdateCellValueRequest, string>, ICellValueClient {
    public CellValueClient(HttpClient http, IOptions<TemplateClientOptions> opts) : base(http, opts.Value.ServerUrl) { }
    protected override Uri BaseUrl => new(BaseUri + ApiRoutes.CellValues.Values);
    protected override Uri GetUriForId(string id) => new(BaseUri + ApiRoutes.CellValues.ForValue(id));
    protected override Uri GetUriForPagination(int offset, int limit) => new(BaseUri + ApiRoutes.CellValues.ForPagination(offset, limit));
}
