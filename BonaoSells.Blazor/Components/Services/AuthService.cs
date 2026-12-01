using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace BonaoSells.Blazor.Components.Services;

public class AuthService
{
    private readonly HttpClient _http;
    public bool IsAuthenticated { get; private set; }
    public string? Token { get; private set; }
    public string? NombreUsuario { get; private set; }

    public AuthService(HttpClient http)
    {
        _http = http;
    }

    public async Task<bool> LoginAsync(string nombreUsuario, string contrasena)
    {
        var payload = new { nombreUsuario, contrasena };
        var response = await _http.PostAsJsonAsync("api/Usuarios/login", payload);
        if (response.IsSuccessStatusCode)
        {
            var token = await response.Content.ReadFromJsonAsync<string>();
            Token = token;
            IsAuthenticated = true;
            NombreUsuario = nombreUsuario;
            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            return true;
        }
        return false;
    }

    public async Task<bool> RegisterAsync(string nombreUsuario, string contrasena)
    {
        var payload = new { nombreUsuario, contrasena };
        var response = await _http.PostAsJsonAsync("api/Usuarios/register", payload);
        return response.IsSuccessStatusCode;
    }

    public void Logout()
    {
        IsAuthenticated = false;
        Token = null;
        NombreUsuario = null;
        _http.DefaultRequestHeaders.Authorization = null;
    }
}
