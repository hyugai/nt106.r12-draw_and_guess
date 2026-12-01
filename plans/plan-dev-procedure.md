# phase-1
## step-1
```bash
mkdir -p src/modules tests docs
```

```bash
dotnew new gitignore
```

## step-2
```bash
dotnet new sln -n draw-and-guess --format sln
```

## step-3
```bash
dotnet new web \
    -o src/server \
    -f net10.0
```

```bash
for module in auth rooms gameplay history; do
    dotnet new classlib \
        -o src/modules/${module} \
        -f net10.0
done
```

```bash
dotnet new classlib \
    -o src/contracts \
    -f net10.0
```

```bash
find src -name '*.csproj' \
    -exec dotnet sln draw-and-guess.sln add {} \;
```

```bash
find src -name 'Class1.cs' -delete
```

## step-4
```bash
for module in auth rooms gameplay history; do
    dotnet add src/server/server.csproj reference \
        src/modules/${module}/${module}.csproj

    dotnet add src/modules/${module}/${module}.csproj reference \
        src/contracts/contracts.csproj
done

dotnet add src/server/server.csproj reference \
    src/contracts/contracts.csproj
```

## step-5
```bash
for module in auth history; do
    dotnet add src/modules/${module}/${module}.csproj \
        package Microsoft.EntityFrameworkCore.SqlServer \
        --version '10.0.*'
done
```

```bash
dotnet add src/server package \
    Microsoft.AspNetCore.Authentication.JwtBearer \
    --version '10.0.*'
```

```bash
for module in auth rooms gameplay history; do
    sed -i '1a \
    <ItemGroup> \
        <FrameworkReference Include="Microsoft.AspNetCore.App" /> \
    </ItemGroup> \
    ' src/modules/${module}/${module}.csproj
done
```

# phase-2
## step-6
```bash
for module in auth rooms gameplay history; do
    mkdir -p src/modules/${module}/internal
done

mkdir -p src/contracts/{auth,rooms,gameplay,history}
mkdir -p src/server/{endpoints,hubs}
```

## step-7
```bash
for module in Auth Rooms Gameplay History; do
    cat > "src/modules/${module,,}/${module,,}-module.cs" <<EOF
using Microsoft.Extensions.DependencyInjection;

namespace draw_and_guess.${module,,};

public static class ${module}Module
{
    public static IServiceCollection Add${module}Module(
        this IServiceCollection services)
    {
        return services;
    }
}
EOF
done
```

## step-8
```bash
cat > "src/server/Program.cs" <<EOF
using draw_and_guess.auth;
using draw_and_guess.rooms;
using draw_and_guess.gameplay;
using draw_and_guess.history;

var builder = WebApplication.CreateBuilder(args);

// transport
builder.Services.AddSignalR();
builder.Services.AddAuthorization();

// modules
builder.Services.AddAuthModule();
builder.Services.AddRoomsModule();
builder.Services.AddGameplayModule();
builder.Services.AddHistoryModule();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new
{
    Status = "Healthy",
    Timestamp = DateTimeOffset.UtcNow
}));

app.Run();

public partial class Program { }
EOF
```

## step-9
```bash
dotnet run --project src/server --urls http://localhost:8080

curl http://localhost:8080/health
```

# phase-3
## step-10
```bash
cat > "src/server/Dockerfile" <<EOF
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY . .

RUN dotnet restore src/server/server.csproj

RUN dotnet publish src/server/server.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

USER $APP_UID

ENTRYPOINT ["dotnet", "server.dll"]
EOF
```

## step-11
```bash
cat > "compose.yaml" <<EOF
name: draw-and-guess

services:
  server:
    build:
      context: .
      dockerfile: src/server/Dockerfile

    ports:
      - "8080:8080"

    environment:
      ASPNETCORE_ENVIRONMENT: Development
      ASPNETCORE_HTTP_PORTS: 8080

      ConnectionStrings__Default: >-
        Server=sqlserver,1433;
        Database=DrawAndGuess;
        User Id=sa;
        Password=${MSSQL_SA_PASSWORD};
        Encrypt=True;
        TrustServerCertificate=True;

      Jwt__Key: ${JWT_SECRET}
      Jwt__Issuer: draw-and-guess.server
      Jwt__Audience: draw-and-guess.client

    depends_on:
      sqlserver:
        condition: service_healthy

    restart: unless-stopped

  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest

    environment:
      ACCEPT_EULA: "Y"
      MSSQL_PID: Developer
      MSSQL_SA_PASSWORD: ${MSSQL_SA_PASSWORD}

    ports:
      - "127.0.0.1:1433:1433"

    volumes:
      - sql-data:/var/opt/mssql

    healthcheck:
      test:
        - CMD-SHELL
        - >
          /opt/mssql-tools18/bin/sqlcmd
          -S localhost
          -U sa
          -P "$$MSSQL_SA_PASSWORD"
          -C -Q "SELECT 1" -b

      interval: 10s
      timeout: 5s
      retries: 15
      start_period: 30s

    restart: unless-stopped

volumes:
  sql-data:
EOF
```

## step-12
```bash
printf 'MSSQL_SA_PASSWORD=Aa1!%s\nJWT_SECRET=%s\n' \
    "$(openssl rand -hex 16)" \
    "$(openssl rand -hex 32)" > .env

chmod 600 .env
```

```bash
cat > ".dockerignore" <<EOF
.git
.env
.env.*
**/bin
**/obj
**/.vs
tests/
EOF
```

```bash
docker compose up -d --build

docker compose ps

docker compose logs -f server
```
```bash
curl http://localhost:8080/health

docker compose exec sqlserver sh -c \
    '/opt/mssql-tools18/bin/sqlcmd \
    -S localhost \
    -U sa \
    -P "$MSSQL_SA_PASSWORD" \
    -C -Q "SELECT @@VERSION"'
```

## step-13
```bash
dotnet add src/server package Microsoft.Data.SqlClient

sed -i "1i using Microsoft.Data.SqlClient;" src/server/Program.cs
```

```bash
cat << 'EOF' > /tmp/health_check.cs
if (app.Environment.IsDevelopment())
{
    app.MapGet("/health/db", async (IConfiguration config) =>
    {
        var connectionString = config
            .GetConnectionString("Default");

        var builder = new SqlConnectionStringBuilder(
            connectionString)
        {
            InitialCatalog = "master"
        };

        await using var connection =
            new SqlConnection(builder.ConnectionString);

        await connection.OpenAsync();

        await using var command =
            new SqlCommand("SELECT 1", connection);

        var result = await command.ExecuteScalarAsync();

        return Results.Ok(new
        {
            Database = "Connected",
            Result = result
        });
    });
}
EOF

LINE=$(awk '/app\.Run\(\)/ {print NR; exit}' src/server/Program.cs)
sed -i "$((LINE - 1))r /tmp/health_check.cs" src/server/Program.cs
rm /tmp/health_check.cs
```

```bash
docker compose up -d --build server

curl http://localhost:8080/health/db
```

## step-14
```bash
cat > "src/contracts/player-identity.cs" <<EOF
namespace draw_and_guess.contracts;

public sealed record PlayerIdentity(
    Guid UserId,
    string Username
);
EOF
```

```bash
cat > "src/contracts/auth/auth-contracts.cs" <<EOF
namespace draw_and_guess.contracts.auth;

public sealed record LoginRequest(
    string Username,
    string Password
);

public sealed record RegisterRequest(
    string Username,
    string Password
);

public sealed record AuthResult(
    Guid UserId,
    string Username,
    string AccessToken
);

public interface IAuthService
{
    Task<AuthResult?> LoginAsync(
        LoginRequest request,
        CancellationToken ct = default);

    Task<AuthResult?> RegisterAsync(
        RegisterRequest request,
        CancellationToken ct = default);
}
EOF
```

```bash
cat > "src/contracts/rooms/room-contracts.cs" <<EOF
namespace draw_and_guess.contracts.rooms;

public sealed record CreateRoomRequest(
    string Name,
    int MaxPlayers
);

public sealed record RoomPlayer(
    Guid UserId,
    string Username
);

public sealed record RoomSnapshot(
    Guid RoomId,
    string Name,
    Guid HostId,
    int MaxPlayers,
    IReadOnlyList<RoomPlayer> Players,
    bool IsPlaying
);

public interface IRoomService
{
    RoomSnapshot CreateRoom(
        CreateRoomRequest request,
        PlayerIdentity player,
        string connectionId);

    RoomSnapshot JoinRoom(
        Guid roomId,
        PlayerIdentity player,
        string connectionId);

    RoomSnapshot? GetRoom(Guid roomId);

    IReadOnlyList<RoomSnapshot> GetRooms();

    void LeaveRoom(
        Guid roomId,
        Guid userId,
        string connectionId);
}
EOF
```

```bash
cat > "src/contracts/gameplay/game-contracts.cs" <<EOF
namespace drawandguess.contracts.gameplay;

public sealed record DrawingPoint(
    float X,
    float Y
);

public sealed record DrawingStroke(
    DrawingPoint Start,
    DrawingPoint End,
    string Color,
    float Width
);

public sealed record PlayerScore(
    Guid UserId,
    string Username,
    int Score
);

public sealed record GameOverResult(
    Guid MatchId,
    Guid RoomId,
    IReadOnlyList<PlayerScore> Scores
);

public interface IGameService
{
    Task StartGameAsync(
        Guid roomId,
        Guid callerId,
        CancellationToken ct = default);

    Task SubmitGuessAsync(
        Guid roomId,
        Guid callerId,
        string guess,
        CancellationToken ct = default);

    Task SubmitDrawingAsync(
        Guid roomId,
        Guid callerId,
        DrawingStroke stroke,
        CancellationToken ct = default);
}
EOF
```

```bash
cat > "src/contracts/history/match-completed-event.cs" <<EOF
namespace draw_and_guess.contracts.history;

public sealed record MatchPlayerResult(
    Guid UserId,
    string Username,
    int FinalScore
);

public sealed record MatchCompletedEvent(
    Guid MatchId,
    Guid RoomId,
    DateTimeOffset CompletedAt,
    IReadOnlyList<MatchPlayerResult> Players
);

public interface IMatchEventPublisher
{
    ValueTask PublishAsync(
        MatchCompletedEvent match,
        CancellationToken ct = default);
}
EOF
```
