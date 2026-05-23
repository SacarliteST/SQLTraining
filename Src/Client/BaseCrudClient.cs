using System.Net;
using System.Net.Http.Json;
using SqlTraining.Contracts;

namespace SqlTraining.Client;

/// <summary>
/// Базовая реализация CRUD-клиента.
/// </summary>
internal abstract class BaseCrudClient<TResponse, TCreateRequest, TUpdateRequest, TKey> :
    IBaseCrudClient<TResponse, TCreateRequest, TUpdateRequest, TKey>
    where TResponse : class
    where TCreateRequest : class
    where TUpdateRequest : class
{
    protected readonly HttpClient HttpClient;
    protected readonly Uri BaseUri;

    protected BaseCrudClient(HttpClient httpClient, Uri baseUri)
    {
        HttpClient = httpClient;
        HttpClient.Timeout = TimeSpan.FromMinutes(5);
        BaseUri = baseUri;
    }

    public async Task<TResponse> CreateAsync(TCreateRequest createRequest, CancellationToken cancellationToken = default)
    {
        var response = await HttpClient.PostAsJsonAsync(BaseUrl, createRequest, cancellationToken);
        return await ReadFromResponseOrThrowAsync<TResponse>(response, cancellationToken);
    }

    public async Task DeleteAsync(TKey id, CancellationToken cancellationToken = default)
    {
        var url = GetUriForId(id);
        await HttpClient.DeleteAsync(url, cancellationToken);
    }

    public async Task<PageResponse<TResponse>> GetWithPagingAsync(int limit, int offset, CancellationToken cancellationToken = default)
    {
        var url = GetUriForPagination(offset, limit);
        var response = await HttpClient.GetAsync(url, cancellationToken);
        return await ReadFromResponseOrThrowAsync<PageResponse<TResponse>>(response, cancellationToken);
    }

    public async Task<TResponse?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default)
    {
        var url = GetUriForId(id);
        var response = await HttpClient.GetAsync(url, cancellationToken);
        if (response.StatusCode is HttpStatusCode.NotFound)
        {
            return null;
        }

        return await ReadFromResponseOrThrowAsync<TResponse>(response, cancellationToken);
    }

    public async Task<TResponse?> UpdateAsync(TKey id, TUpdateRequest updateRequest, CancellationToken cancellationToken = default)
    {
        var url = GetUriForId(id);
        var response = await HttpClient.PutAsJsonAsync(url, updateRequest, cancellationToken);
        if (response.StatusCode is HttpStatusCode.NotFound)
        {
            return null;
        }

        return await ReadFromResponseOrThrowAsync<TResponse>(response, cancellationToken);
    }

    protected abstract Uri GetUriForId(TKey id);
    protected abstract Uri GetUriForPagination(int offset, int limit);
    protected abstract Uri BaseUrl { get; }

    private static async Task<T> ReadFromResponseOrThrowAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        return await response.Content.ReadFromJsonAsync<T>(cancellationToken)
               ?? throw new InvalidResponseFormatException();
    }
}
