using System.Net.Http.Json;
using Progect_A.Front.Models;

namespace Progect_A.Front.Services;

public sealed class VenueApiService
{
    private readonly IHttpClientFactory _clientFactory;

    public VenueApiService(IHttpClientFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    public async Task<List<VenueDto>> GetAllAsync()
    {
        using var client = _clientFactory.CreateClient("API");

        return await client.GetFromJsonAsync<List<VenueDto>>(
            "api/venues") ?? new List<VenueDto>();
    }

    public async Task<(bool Success, string? Error)> CreateAsync(
        VenueFormModel model)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.PostAsJsonAsync(
            "api/venues",
            BuildPayload(model));

        return await ApiResponseReader.ReadAsync(response);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(
        Guid id,
        VenueFormModel model)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.PutAsJsonAsync(
            $"api/venues/{id}",
            BuildPayload(model));

        return await ApiResponseReader.ReadAsync(response);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(Guid id)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.DeleteAsync($"api/venues/{id}");

        return await ApiResponseReader.ReadAsync(response);
    }

    private static object BuildPayload(VenueFormModel model) => new
    {
        model.Name,
        City = NullIfEmpty(model.City),
        Address = NullIfEmpty(model.Address),
        Room = NullIfEmpty(model.Room),
        OnlineUrl = NullIfEmpty(model.OnlineUrl)
    };

    private static string? NullIfEmpty(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value;
}