using System.Net.Http.Json;
using Progect_A.Front.Models;

namespace Progect_A.Front.Services;

public sealed class OrganizationApiService
{
    private readonly IHttpClientFactory _clientFactory;

    public OrganizationApiService(IHttpClientFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    public async Task<List<OrganizationDto>> GetAllAsync()
    {
        using var client = _clientFactory.CreateClient("API");

        return await client.GetFromJsonAsync<List<OrganizationDto>>(
            "api/organizations") ?? new List<OrganizationDto>();
    }

    public async Task<(bool Success, string? Error)> CreateAsync(
        OrganizationFormModel model)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.PostAsJsonAsync(
            "api/organizations",
            BuildPayload(model));

        return await ApiResponseReader.ReadAsync(response);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(
        Guid id,
        OrganizationFormModel model)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.PutAsJsonAsync(
            $"api/organizations/{id}",
            BuildPayload(model));

        return await ApiResponseReader.ReadAsync(response);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(Guid id)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.DeleteAsync($"api/organizations/{id}");

        return await ApiResponseReader.ReadAsync(response);
    }

    private static object BuildPayload(OrganizationFormModel model) => new
    {
        model.Name,
        ShortName = NullIfEmpty(model.ShortName),
        Country = NullIfEmpty(model.Country),
        City = NullIfEmpty(model.City)
    };

    private static string? NullIfEmpty(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value;
}