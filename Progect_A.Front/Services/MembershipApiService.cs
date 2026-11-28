using System.Net.Http.Json;
using Progect_A.Front.Models;

namespace Progect_A.Front.Services;

public sealed class MembershipApiService
{
    private readonly IHttpClientFactory _clientFactory;

    public MembershipApiService(IHttpClientFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    public async Task<List<MembershipDto>> GetAllAsync(Guid committeeId)
    {
        using var client = _clientFactory.CreateClient("API");

        return await client.GetFromJsonAsync<List<MembershipDto>>(
            $"api/committees/{committeeId}/memberships")
            ?? new List<MembershipDto>();
    }

    public async Task<(bool Success, string? Error)> CreateAsync(
        Guid committeeId,
        Guid personId,
        string role)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.PostAsJsonAsync(
            $"api/committees/{committeeId}/memberships",
            new { PersonId = personId, Role = role });

        return await ApiResponseReader.ReadAsync(response);
    }

    public async Task<(bool Success, string? Error)> UpdateRoleAsync(
        Guid committeeId,
        Guid id,
        string role)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.PutAsJsonAsync(
            $"api/committees/{committeeId}/memberships/{id}/role",
            new { Role = role });

        return await ApiResponseReader.ReadAsync(response);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(
        Guid committeeId,
        Guid id)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.DeleteAsync(
            $"api/committees/{committeeId}/memberships/{id}");

        return await ApiResponseReader.ReadAsync(response);
    }
}