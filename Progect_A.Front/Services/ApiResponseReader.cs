using System.Text.Json;

namespace Progect_A.Front.Services;

public static class ApiResponseReader
{
    public static async Task<(bool Success, string? Error)> ReadAsync(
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
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;

            if (root.ValueKind == JsonValueKind.Object)
            {
                if (root.TryGetProperty("message", out var message) &&
                    message.ValueKind == JsonValueKind.String)
                {
                    return (false, message.GetString());
                }

                if (root.TryGetProperty("errors", out var errors) &&
                    errors.ValueKind == JsonValueKind.Object)
                {
                    var texts = errors.EnumerateObject()
                        .Where(p => p.Value.ValueKind == JsonValueKind.Array)
                        .SelectMany(p => p.Value.EnumerateArray())
                        .Where(x => x.ValueKind == JsonValueKind.String)
                        .Select(x => x.GetString())
                        .Where(x => !string.IsNullOrWhiteSpace(x));

                    var text = string.Join(" ", texts);

                    if (text.Length > 0)
                    {
                        return (false, text);
                    }
                }
            }
        }
        catch (JsonException)
        {
        }

        return (false, fallback);
    }
}