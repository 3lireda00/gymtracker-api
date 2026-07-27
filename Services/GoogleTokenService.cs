using System.Text.Json;

namespace GymTracker.Api.Services;

public sealed record GoogleUser(string Subject, string Email, string Name);

public sealed class GoogleTokenService(HttpClient http, IConfiguration config)
{
    public async Task<GoogleUser?> ValidateAsync(string idToken, CancellationToken cancellationToken)
    {
        var response = await http.GetAsync($"https://oauth2.googleapis.com/tokeninfo?id_token={Uri.EscapeDataString(idToken)}", cancellationToken);
        if (!response.IsSuccessStatusCode) return null;
        using var json = JsonDocument.Parse(await response.Content.ReadAsStreamAsync(cancellationToken));
        var root = json.RootElement;
        if (!root.TryGetProperty("aud", out var audience) || audience.GetString() != config["GoogleAuth:ClientId"] ||
            !root.TryGetProperty("email_verified", out var verified) || verified.GetString() != "true") return null;
        return new GoogleUser(root.GetProperty("sub").GetString()!, root.GetProperty("email").GetString()!, root.TryGetProperty("name", out var name) ? name.GetString() ?? "Gym Tracker User" : "Gym Tracker User");
    }
}
