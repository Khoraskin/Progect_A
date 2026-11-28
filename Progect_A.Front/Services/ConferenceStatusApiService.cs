using System.Net.Http.Json;
using Progect_A.Front.Models;

namespace Progect_A.Front.Services;

public sealed class ConferenceStatusApiService
{
    private readonly IHttpClientFactory _clientFactory;

    public ConferenceStatusApiService(IHttpClientFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    public async Task<List<ConferenceStatusDto>> GetAllAsync()
    {
        using var client = _clientFactory.CreateClient("API");

        return await client.GetFromJsonAsync<List<ConferenceStatusDto>>(
            "api/conference-statuses") ?? new List<ConferenceStatusDto>();
    }

    public async Task<(bool Success, string? Error)> CreateAsync(
        ConferenceStatusFormModel model)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.PostAsJsonAsync(
            "api/conference-statuses",
            new { model.Name, model.Description });

        return await ApiResponseReader.ReadAsync(response);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(
        Guid id,
        ConferenceStatusFormModel model)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.PutAsJsonAsync(
            $"api/conference-statuses/{id}",
            new { model.Name, model.Description });

        return await ApiResponseReader.ReadAsync(response);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(Guid id)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.DeleteAsync($"api/conference-statuses/{id}");

        return await ApiResponseReader.ReadAsync(response);
    }
}