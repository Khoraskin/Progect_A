using System.Net.Http.Json;
using Progect_A.Front.Models;

namespace Progect_A.Front.Services;

public sealed class PersonApiService
{
    private readonly IHttpClientFactory _clientFactory;

    public PersonApiService(IHttpClientFactory clientFactory)
    {
        _clientFactory = clientFactory;
    }

    public async Task<List<PersonDto>> GetAllAsync()
    {
        using var client = _clientFactory.CreateClient("API");

        return await client.GetFromJsonAsync<List<PersonDto>>(
            "api/persons") ?? new List<PersonDto>();
    }

    public async Task<(bool Success, string? Error)> CreateAsync(
        PersonFormModel model)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.PostAsJsonAsync(
            "api/persons",
            BuildPayload(model));

        return await ApiResponseReader.ReadAsync(response);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(
        Guid id,
        PersonFormModel model)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.PutAsJsonAsync(
            $"api/persons/{id}",
            BuildPayload(model));

        return await ApiResponseReader.ReadAsync(response);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(Guid id)
    {
        using var client = _clientFactory.CreateClient("API");

        var response = await client.DeleteAsync($"api/persons/{id}");

        return await ApiResponseReader.ReadAsync(response);
    }

    private static object BuildPayload(PersonFormModel model) => new
    {
        model.LastName,
        model.FirstName,
        Patronymic = NullIfEmpty(model.Patronymic),
        AcademicDegree = NullIfEmpty(model.AcademicDegree),
        AcademicTitle = NullIfEmpty(model.AcademicTitle),
        model.OrganizationId
    };

    private static string? NullIfEmpty(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value;
}