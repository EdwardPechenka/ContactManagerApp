using System.Text;
using System.Text.Json;
using Lab4.Models;

namespace Lab4.Services;

public record ApiResult<T>(T Data, int StatusCode, string StatusText, string Method, string Endpoint);

public class RestService
{
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _options;

    public const string BaseUrl = "https://jsonplaceholder.typicode.com/users";

    public RestService(HttpClient client)
    {
        _client = client;
        _options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public async Task<ApiResult<List<ContactUser>>> GetContactsAsync()
    {
        using var response = await _client.GetAsync(BaseUrl);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var data = JsonSerializer.Deserialize<List<ContactUser>>(json, _options) ?? new List<ContactUser>();

        return new ApiResult<List<ContactUser>>(
            data, (int)response.StatusCode, FormatStatus(response), "GET", "/users");
    }

    public async Task<ApiResult<ContactUser?>> GetContactAsync(int id)
    {
        using var response = await _client.GetAsync($"{BaseUrl}/{id}");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var data = JsonSerializer.Deserialize<ContactUser>(json, _options);

        return new ApiResult<ContactUser?>(
            data, (int)response.StatusCode, FormatStatus(response), "GET", $"/users/{id}");
    }

    public async Task<ApiResult<ContactUser>> CreateContactAsync(ContactUser contact)
    {
        var json = JsonSerializer.Serialize(contact, _options);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await _client.PostAsync(BaseUrl, content);
        response.EnsureSuccessStatusCode();

        var resultJson = await response.Content.ReadAsStringAsync();
        var created = JsonSerializer.Deserialize<ContactUser>(resultJson, _options) ?? contact;

        return new ApiResult<ContactUser>(
            created, (int)response.StatusCode, FormatStatus(response), "POST", "/users");
    }

    public async Task<ApiResult<ContactUser>> UpdateContactAsync(ContactUser contact)
    {
        var json = JsonSerializer.Serialize(contact, _options);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await _client.PutAsync($"{BaseUrl}/{contact.Id}", content);
        response.EnsureSuccessStatusCode();

        var resultJson = await response.Content.ReadAsStringAsync();
        var updated = JsonSerializer.Deserialize<ContactUser>(resultJson, _options) ?? contact;

        return new ApiResult<ContactUser>(
            updated, (int)response.StatusCode, FormatStatus(response), "PUT", $"/users/{contact.Id}");
    }

    public async Task<ApiResult<bool>> DeleteContactAsync(int id)
    {
        using var response = await _client.DeleteAsync($"{BaseUrl}/{id}");
        response.EnsureSuccessStatusCode();

        return new ApiResult<bool>(
            true, (int)response.StatusCode, FormatStatus(response), "DELETE", $"/users/{id}");
    }

    private static string FormatStatus(HttpResponseMessage response) =>
        $"{(int)response.StatusCode} {response.ReasonPhrase ?? response.StatusCode.ToString()}";
}