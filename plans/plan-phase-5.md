# phase-5
## step-15
```bash
cat > "src/server/hubs/game-hub.cs" <<EOF
using Microsoft.AspNetCore.SignalR;

namespace draw_and_guess.server.hubs;

public sealed class GameHub : Hub
{
    public string Ping()
    {
        return "Pong";
    }
}
EOF
```

```bash
sed -i '1i using draw_and_guess.server.hubs;' src/server/Program.cs
```

```bash
LINE=$(awk '/app\.Run\(\)/ {print NR; exit}' src/server/Program.cs)
sed -i "$((LINE - 1))i app.MapHub<GameHub>("/hubs/game");" src/server/Program.cs
```

## step-16
```bash
dotnet new console \
    -o tools/smoke-client

dotnet add tools/smoke-client package \
    Microsoft.AspNetCore.SignalR.Client \
    --version '10.0.*'
```

```bash
cat > "tools/smoke-client/Program.cs" <<EOF
using Microsoft.AspNetCore.SignalR.Client;

var connection = new HubConnectionBuilder()
    .WithUrl("http://localhost:8080/hubs/game")
    .Build();

await connection.StartAsync();

Console.WriteLine("Connected to game server");

var response = await connection.InvokeAsync<string>("Ping");

Console.WriteLine($"Server response: {response}");

await connection.DisposeAsync();
EOF
```
