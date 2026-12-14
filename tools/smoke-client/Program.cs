using Microsoft.AspNetCore.SignalR.Client;

var token = Environment.GetEnvironmentVariable("DRAW_GUESS_ACCESS_TOKEN");
if (string.IsNullOrWhiteSpace(token))
{
    Console.Error.WriteLine("Set DRAW_GUESS_ACCESS_TOKEN to an access token from /api/auth/login.");
    return 1;
}

var hubUrl = args.FirstOrDefault() ?? "http://localhost:8080/hubs/game";
await using var connection = new HubConnectionBuilder()
    .WithUrl(hubUrl, options => options.AccessTokenProvider = () => Task.FromResult<string?>(token))
    .Build();

await connection.StartAsync();
var response = await connection.InvokeAsync<string>("Ping");
Console.WriteLine($"Server response: {response}");
return response == "Pong" ? 0 : 1;
