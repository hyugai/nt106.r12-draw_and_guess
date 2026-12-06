using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.SignalR.Client;

// End-to-end smoke test: register (or reuse) a user, log in over HTTP,
// then connect to the authorized hub with the JWT and call Ping.
//
// Usage: dotnet run --project tools/smoke-client [baseUrl] [username] [password]

var baseUrl = args.ElementAtOrDefault(0) ?? "http://localhost:8080";
var username = args.ElementAtOrDefault(1) ?? "smoke_user";
var password = args.ElementAtOrDefault(2) ?? "Smoke123";

using var http = new HttpClient { BaseAddress = new Uri(baseUrl) };

var register = await http.PostAsJsonAsync(
    "/api/auth/register", new { username, password });

Console.WriteLine($"Register: {(int)register.StatusCode} {register.StatusCode}");

if (register.StatusCode is not (HttpStatusCode.OK or HttpStatusCode.Conflict))
{
    Console.WriteLine(await register.Content.ReadAsStringAsync());
    return 1;
}

var login = await http.PostAsJsonAsync(
    "/api/auth/login", new { username, password });

Console.WriteLine($"Login: {(int)login.StatusCode} {login.StatusCode}");

if (!login.IsSuccessStatusCode)
    return 1;

var auth = await login.Content.ReadFromJsonAsync<AuthResponse>()
    ?? throw new InvalidOperationException("Empty login response.");

Console.WriteLine($"Logged in as {auth.Username} ({auth.UserId}), token expires {auth.ExpiresAt:u}");

var connection = new HubConnectionBuilder()
    .WithUrl($"{baseUrl}/hubs/game", options =>
    {
        options.AccessTokenProvider = () => Task.FromResult<string?>(auth.AccessToken);
    })
    .Build();

await connection.StartAsync();

Console.WriteLine("Connected to game server (authenticated)");

var response = await connection.InvokeAsync<string>("Ping");

Console.WriteLine($"Server response: {response}");

await connection.DisposeAsync();

return 0;

internal sealed record AuthResponse(
    Guid UserId,
    string Username,
    string AccessToken,
    DateTimeOffset ExpiresAt);
