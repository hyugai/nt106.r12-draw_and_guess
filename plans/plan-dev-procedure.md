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
```bash
for module in auth rooms gameplay history; do
    mkdir -p src/modules/${module}/internal
done

mkdir -p src/contracts/{auth,rooms,gameplay,history}
mkdir -p src/server/{endpoints,hubs}
```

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

```bash
dotnet run --project src/server --urls http://localhost:8080

curl http://localhost:8080/health
```

# phase-3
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
