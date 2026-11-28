using System.Net.Http.Json;
using System.Text.Json;
using Progect_A.Front.Models;

namespace Progect_A.Front.Services;

public sealed class ConferenceApiService
{
    private readonly IHttpClientFactory _clientFactory;

    public ConferenceApiService(IHttpClientFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    public async Task<List<ConferenceDto>> GetAllAsync()
    {
        using var client = _clientFactory.CreateClient("API");

        return await client.GetFromJsonAsync<List<ConferenceDto>>(
            "api/conferences") ?? new List<ConferenceDto>();
    }

    public async Task<(bool Success, string? Error)> CreateAsync(
        ConferenceFormModel model)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.PostAsJsonAsync(
            "api/conferences",
            BuildPayload(model));

        return await ReadResultAsync(response);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(
        Guid id,
        ConferenceFormModel model)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.PutAsJsonAsync(
            $"api/conferences/{id}",
            BuildPayload(model));

        return await ReadResultAsync(response);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(Guid id)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.DeleteAsync($"api/conferences/{id}");

        return await ReadResultAsync(response);
    }

    private static object BuildPayload(ConferenceFormModel model) => new
    {
        model.Name,
        model.Description,
        model.Level,
        StartsAt = ToUtc(model.StartsAt),
        EndsAt = ToUtc(model.EndsAt),
        model.Format,
        model.ContactEmail,
        model.StatusId
    };

    private static DateTime ToUtc(DateTime value) =>
        DateTime.SpecifyKind(value, DateTimeKind.Local).ToUniversalTime();

    private static async Task<(bool Success, string? Error)> ReadResultAsync(
        HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return (true, null);
        }

        var fallback = $"API вернул ошибку {(int)response.StatusCode}.";
        var body = await response.Content.ReadAsStringAsync();

        if (string.IsNullOrWhiteSpace(body))
        {
            return (false, fallback);
        }

        try
        {
            var error = JsonSerializer.Deserialize<ApiError>(
                body,
                new JsonSerializerOptions(JsonSerializerDefaults.Web));

            return (false, error?.Message ?? fallback);
        }
        catch (JsonException)
        {
            return (false, fallback);
        }
    }

    private sealed record ApiError(string? Message);
}