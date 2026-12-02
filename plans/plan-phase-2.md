# phase-2
## step-6
```bash
for module in auth rooms gameplay history; do
    mkdir -p src/modules/${module}/implementation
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


