using System.Net.Http.Json;
using Progect_A.Front.Models;

namespace Progect_A.Front.Services;

public sealed class CommitteeApiService
{
    private readonly IHttpClientFactory _clientFactory;

    public CommitteeApiService(IHttpClientFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    public async Task<List<ConferenceOptionDto>> GetConferencesAsync()
    {
        using var client = _clientFactory.CreateClient("API");

        return await client.GetFromJsonAsync<List<ConferenceOptionDto>>(
            "api/conferences") ?? new List<ConferenceOptionDto>();
    }

    public async Task<List<CommitteeDto>> GetAllAsync(Guid conferenceId)
    {
        using var client = _clientFactory.CreateClient("API");

        return await client.GetFromJsonAsync<List<CommitteeDto>>(
            $"api/conferences/{conferenceId}/committees")
            ?? new List<CommitteeDto>();
    }

    public async Task<(bool Success, string? Error)> CreateAsync(
        Guid conferenceId,
        CommitteeFormModel model)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.PostAsJsonAsync(
            $"api/conferences/{conferenceId}/committees",
            BuildPayload(model));

        return await ApiResponseReader.ReadAsync(response);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(
        Guid conferenceId,
        Guid id,
        CommitteeFormModel model)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.PutAsJsonAsync(
            $"api/conferences/{conferenceId}/committees/{id}",
            BuildPayload(model));

        return await ApiResponseReader.ReadAsync(response);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(
        Guid conferenceId,
        Guid id)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.DeleteAsync(
            $"api/conferences/{conferenceId}/committees/{id}");

        return await ApiResponseReader.ReadAsync(response);
    }

    private static object BuildPayload(CommitteeFormModel model) => new
    {
        model.Type,
        Description = string.IsNullOrWhiteSpace(model.Description)
            ? null
            : model.Description
    };
}