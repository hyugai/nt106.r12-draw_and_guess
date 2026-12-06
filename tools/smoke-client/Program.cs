using Microsoft.AspNetCore.SignalR.Client;

var connection = new HubConnectionBuilder()
    .WithUrl("http://localhost:8080/hubs/game")
    .Build();

await connection.StartAsync();

Console.WriteLine("Connected to game server");

var response = await connection.InvokeAsync<string>("Ping");

Console.WriteLine($"Server response: {response}");

await connection.DisposeAsync();
