using System.Net.Http.Headers;
using System.Net.Http.Json;
using Usermanagment.Web.Models;

namespace Usermanagment.Web.Services;

public sealed class UserApiClient(HttpClient httpClient)
{
    public async Task<LoginResponse?> LoginAsync(LoginViewModel request, CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsJsonAsync("api/auth/login", request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<LoginResponse>(cancellationToken);
    }

    public async Task<IReadOnlyList<UserViewModel>> GetUsersAsync(string token, CancellationToken cancellationToken)
    {
        using var request = CreateRequest(HttpMethod.Get, "api/admin/users", token);
        using var response = await httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<List<UserViewModel>>(cancellationToken) ?? [];
    }

    public async Task<UserViewModel?> GetUserAsync(int id, string token, CancellationToken cancellationToken)
    {
        using var request = CreateRequest(HttpMethod.Get, $"api/admin/users/{id}", token);
        using var response = await httpClient.SendAsync(request, cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<UserViewModel>(cancellationToken);
    }

    public async Task CreateUserAsync(CreateUserViewModel user, string token, CancellationToken cancellationToken)
    {
        using var request = CreateRequest(HttpMethod.Post, "api/admin/users", token);
        request.Content = JsonContent.Create(user);
        using var response = await httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response);
    }

    public async Task UpdateUserAsync(EditUserViewModel user, string token, CancellationToken cancellationToken)
    {
        using var request = CreateRequest(HttpMethod.Put, $"api/admin/users/{user.Id}", token);
        request.Content = JsonContent.Create(user);
        using var response = await httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response);
    }

    public async Task DeleteUserAsync(int id, string token, CancellationToken cancellationToken)
    {
        using var request = CreateRequest(HttpMethod.Delete, $"api/admin/users/{id}", token);
        using var response = await httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response);
    }

    private static HttpRequestMessage CreateRequest(HttpMethod method, string uri, string token)
    {
        var request = new HttpRequestMessage(method, uri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var message = await response.Content.ReadAsStringAsync();
        throw new HttpRequestException(string.IsNullOrWhiteSpace(message) ? response.ReasonPhrase : message);
    }
}
