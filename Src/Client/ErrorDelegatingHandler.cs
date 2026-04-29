using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace SqlTraining.Client;

internal sealed class ErrorDelegatingHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = await base.SendAsync(request, cancellationToken);

        if (response.IsSuccessStatusCode || response.StatusCode is HttpStatusCode.NotFound)
        {
            return response;
        }

        var jsonContent = await response.Content.ReadAsStringAsync(cancellationToken);
        var errorMessage = $"Ошибка HTTP {(int)response.StatusCode} ({response.ReasonPhrase}).\n";

        try
        {
            // Пытаемся распарсить как структуру ошибок валидации
            var problem = JsonSerializer.Deserialize<ValidationProblemDetails>(
                jsonContent,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (problem is not null)
            {
                if (!string.IsNullOrEmpty(problem.Title))
                {
                    errorMessage += $"Title: {problem.Title}\n";
                }

                if (!string.IsNullOrEmpty(problem.Detail))
                {
                    errorMessage += $"Detail: {problem.Detail}\n";
                }

                if (problem.Errors is not null && problem.Errors.Count > 0)
                {
                    errorMessage += "Ошибки валидации:\n";
                    foreach (var error in problem.Errors)
                    {
                        errorMessage += $"- {error.Key}: {string.Join(", ", error.Value)}\n";
                    }
                }
            }
            else
            {
                errorMessage += $"Сырой ответ: {jsonContent}";
            }
        }
        catch
        {
            errorMessage += $"Сырой ответ: {jsonContent}";
        }

        throw new HttpRequestException(errorMessage, null, response.StatusCode);
    }
}
