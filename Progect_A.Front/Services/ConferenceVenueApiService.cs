using System.Net.Http.Json;
using Progect_A.Front.Models;

namespace Progect_A.Front.Services;

public sealed class ConferenceVenueApiService
{
    private readonly IHttpClientFactory _clientFactory;

    public ConferenceVenueApiService(IHttpClientFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    public async Task<List<VenueDto>> GetAllAsync(Guid conferenceId)
    {
        using var client = _clientFactory.CreateClient("API");

        return await client.GetFromJsonAsync<List<VenueDto>>(
            $"api/conferences/{conferenceId}/venues")
            ?? new List<VenueDto>();
    }

    public async Task<(bool Success, string? Error)> AddAsync(
        Guid conferenceId,
        Guid venueId)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.PutAsync(
            $"api/conferences/{conferenceId}/venues/{venueId}",
            content: null);

        return await ApiResponseReader.ReadAsync(response);
    }

    public async Task<(bool Success, string? Error)> RemoveAsync(
        Guid conferenceId,
        Guid venueId)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.DeleteAsync(
            $"api/conferences/{conferenceId}/venues/{venueId}");

        return await ApiResponseReader.ReadAsync(response);
    }
}