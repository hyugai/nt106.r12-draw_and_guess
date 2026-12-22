# Draw & Guess — NT106.R12

A real-time multiplayer drawing and guessing game built with **C# / .NET 10**, **ASP.NET Core**, **SignalR**, **WinForms**, and **PostgreSQL 17**. The server follows a modular monolith architecture (one deployable Docker image containing Auth, Rooms, Gameplay, and History modules) and is deployed on Render at `https://draw-and-guess-server-ty96.onrender.com`.

## Table of Contents

- [Installation Guide](#installation-guide)
  - [Local](#local)
    - [Server (Local)](#server-local)
    - [Client (Local)](#client-local)
  - [Remote](#remote)
    - [Client (Remote)](#client-remote)
- [Outstanding Features](#outstanding-features)
- [Project Directory Structure](#project-directory-structure)

---

## Installation Guide

### Local

#### Server (Local)

**Prerequisites:** Git, .NET 10 SDK, Docker Engine / Desktop with Compose v2.

1. Clone the repository and check out `dev` for Google sign-in, the eraser and Redo:
   ```bash
   git clone https://github.com/hyugai/nt106.r12-draw_and_guess.git
   cd nt106.r12-draw_and_guess
   git checkout dev
   ```

2. Create a local `.env` file from [`.env.example`](.env.example) and set strong values (`JWT_SECRET` must be at least 32 UTF-8 bytes):
   ```bash
   cp .env.example .env
   openssl rand -hex 32   # use output as JWT_SECRET
   ```

3. **Option A — Full Docker Compose stack (recommended):**
   ```bash
   docker compose up -d --build
   docker compose ps
   ```
   Compose starts PostgreSQL 17 and the server on `http://localhost:8080`, defaults `ASPNETCORE_ENVIRONMENT=Production`, and sets `Database__MigrateOnStartup=true` so both `auth` and `history` EF Core migrations run automatically on startup.

4. **Option B — Run server directly with `dotnet watch`:**
   ```bash
   docker compose up -d postgres
   dotnet tool restore

   export ConnectionStrings__Default='Host=127.0.0.1;Port=5432;Database=draw_and_guess;Username=game;Password=<local-password>'
   export Jwt__Key='<local-jwt-secret>'
   export Jwt__Issuer='DrawGuess.Server'
   export Jwt__Audience='DrawGuess.Client'

   dotnet ef database update --project src/modules/auth/auth.csproj --startup-project src/server/server.csproj --context AuthDbContext
   dotnet ef database update --project src/modules/history/history.csproj --startup-project src/server/server.csproj --context HistoryDbContext
   dotnet watch --project src/server/server.csproj --urls http://localhost:8080
   ```

5. Verify the server is healthy:
   ```bash
   curl -i http://localhost:8080/health
   curl -i http://localhost:8080/health/ready
   ```
   - `/health` returns `200 OK` (liveness).
   - `/health/ready` returns `200 OK` with `{"status":"Ready","database":"Connected"}` when PostgreSQL is reachable (`503` otherwise).
   - `/health/db` is mapped only in `Development`.

#### Google sign-in (optional)

On the login screen, **Đăng nhập với Google** opens your default browser. The client checks `GET /api/auth/google/config` first. It disables the button if Google is unavailable and offers a retry after a temporary connection failure. Password login remains available.

1. Create a [Desktop app OAuth client](https://developers.google.com/identity/protocols/oauth2/native-app) in Google Cloud. Configure the consent screen for the intended audience. Draw & Guess requests only `openid email profile`. See [Google's testing rules for basic identity scopes](https://support.google.com/cloud/answer/15549945).
2. Keep both credentials on the game server. For Docker Compose, set `GOOGLE_CLIENT_ID` and `GOOGLE_CLIENT_SECRET` in the private `.env` and run `docker compose up -d`. For Render or `dotnet watch`, use `Google__ClientId` and `Google__ClientSecret` and restart the server. Leaving either blank disables Google sign-in.
3. Apply the `AddGoogleSubject` migration, including on existing password-only installations. Both deployment templates enable startup migrations by default.
4. Use HTTPS for a server on another machine. A local server can use HTTP on `localhost` or a loopback IP. For a TLS-terminating proxy, restrict direct access to the backend and have the proxy replace forwarded headers. The server serves the public home page at `/` and the privacy policy at `/privacy`.
5. Choose an account in the browser on the same PC within five minutes. After the browser returns to the temporary loopback callback, check that the game opens the lobby. Sign out, sign in again and verify the same player name and history.

The game uses Google's stable subject identifier to find the player. A password account remains separate even if the email matches. Local and hosted databases have independent player histories. A sign-in transmits the authorization code and PKCE verifier to the game server. Use a trusted server and keep codes, callback URLs and tokens private.

To exercise the complete flow with simulated Google responses and a disposable PostgreSQL database, start Docker and run `dotnet test tests/server.tests --filter FullyQualifiedName~GoogleSignInFlowTests`. Windows client tests run with `dotnet test tests/client.tests`.

#### Client (Local)

**Option 1 — Prebuilt release (recommended, no .NET SDK required):**
1. Download **`draw-and-guess-client-local-win-x64.zip`** from the [latest GitHub Release](https://github.com/hyugai/nt106.r12-draw_and_guess/releases/latest).
2. Extract it and run `client.exe` — it defaults to `http://localhost:8080` (no environment variable required on the host PC).
3. **Connecting from another PC on the same LAN** requires an HTTPS endpoint with a certificate trusted by each player PC for Google sign-in. Set the URL before launching the client.
   ```powershell
   $env:DRAW_GUESS_SERVER_URL = "https://<server-hostname>"
   .\client.exe
   ```

**Option 2 — Run from source (Windows with .NET 10 SDK):**

Because source builds default to the hosted Render server, set `DRAW_GUESS_SERVER_URL=http://localhost:8080` before launching to connect to your local server (restart the client after changing the variable).

**PowerShell (current terminal):**
```powershell
$env:DRAW_GUESS_SERVER_URL = "http://localhost:8080"
dotnet run --project src/client/client.csproj -c Release
```

**CMD (current terminal):**
```cmd
set DRAW_GUESS_SERVER_URL=http://localhost:8080
dotnet run --project src\client\client.csproj -c Release
```

**Persistent Windows user variable:**
```cmd
setx DRAW_GUESS_SERVER_URL "http://localhost:8080"
```
*(Open a new terminal after running `setx`. Remove it later via Environment Variables settings or `reg delete HKCU\Environment /v DRAW_GUESS_SERVER_URL /f`.)*

---

### Remote

#### Client (Remote)

**Option 1 — Prebuilt release (recommended, no .NET SDK required):**
Download **`draw-and-guess-client-remote-win-x64.zip`** from the [latest GitHub Release](https://github.com/hyugai/nt106.r12-draw_and_guess/releases/latest), extract it, and run `client.exe`. It connects to **`https://draw-and-guess-server-ty96.onrender.com`** by default—**no environment variable is required**.

**Option 2 — Build and run from source (Windows with .NET 10 SDK):**

Source builds also connect to **`https://draw-and-guess-server-ty96.onrender.com`** by default (override at build time with `-p:DefaultServerUrl=http://localhost:8080` or at runtime with `DRAW_GUESS_SERVER_URL`).
```powershell
# Build Release executable -> src\client\bin\Release\net10.0-windows\client.exe
dotnet build src/client/client.csproj -c Release

# Or run directly
dotnet run --project src/client/client.csproj -c Release
```

**Publish to share with other Windows players:**
```powershell
# Self-contained (no .NET install required on player PCs)
dotnet publish src/client/client.csproj -c Release -r win-x64 --self-contained true -o publish/client

# Self-contained local build (defaults to http://localhost:8080)
dotnet publish src/client/client.csproj -c Release -r win-x64 --self-contained true -p:DefaultServerUrl=http://localhost:8080 -o publish/client-local

# Smaller framework-dependent build (requires .NET 10 Desktop Runtime)
dotnet publish src/client/client.csproj -c Release -r win-x64 --no-self-contained -o publish/client
```
`Resources/Fonts/*.ttf` are copied automatically during build/publish.

**Gameplay quick notes:**
- Sign up or log in, create or join a room, and share the room ID.
- Each match requires at least **3 connected players** (configurable **3–10 rounds**). If departures drop a room below 3 players, the match is cancelled and remaining players return to the lobby.
- Open **Lịch sử trận đấu** in the lobby to view completed match results.
- **Render free-tier note:** The hosted server sleeps after 15 minutes of inactivity. The first request after sleep may take ~20–60 seconds while the container wakes up (client HTTP timeout is set to 60 seconds). Sleep or restarts drop active in-memory rooms and SignalR connections.

---

## Outstanding Features

- **Real-time multiplayer via SignalR WebSockets (`/hubs/game`)**
  - Room creation, listing, joining, leaving, host tracking, room chat, and disconnect cleanup.
  - Minimum 3 players per match, automatic drawer rotation, 3–10 rounds per match, and score tracking.
- **Synchronized drawing canvas**
  - Normalized stroke wire format (`CanvasWire`) with `Pen`, `Line`, `Rectangle`, `Ellipse`, `Fill` (flood fill), `Undo`, and `Clear` actions broadcast in real time.
- **Bilingual embedded word banks & fair hint system**
  - Embedded English (**839** words) and Vietnamese (**515** words) word lists.
  - Configurable initial hints and progressive letter reveals during each round.
  - Secret-word isolation: `SecretWordAssigned` is sent strictly to the current drawer; guessers receive only masked hints (`HintMask`).
- **Authentication & production security**
  - Registration, login, unique normalized usernames (`409 Conflict` on duplicates), and ASP.NET Core `PasswordHasher` with timing-safe dummy hash verification on unknown users.
  - HS256 JWT issuance/validation (also supported via `?access_token=` for SignalR WebSockets), with fail-fast `JwtOptions` validation outside `Development`.
  - Optional Google sign-in (OAuth 2.0 authorization code + PKCE over a loopback redirect) with server-side code exchange and ID token validation.
  - Built-in fixed-window IP rate limiting on `/api/auth/*` (30 requests/minute per IP) and `ForwardedHeaders` support behind TLS-terminating reverse proxies.
- **Asynchronous match history persistence**
  - Completed matches publish `MatchCompletedEvent` snapshots to a bounded singleton `Channel<T>` consumed by `MatchWorker` with transient-error retries, idempotent duplicate `MatchId` handling, and a bounded 10-second shutdown drain.
  - Authenticated history queries at `GET /api/history/matches` and `GET /api/history/matches/{matchId}` scoped to match participants.
- **Concurrency safety**
  - Per-room synchronization (`GameSynchronizer`) and lifecycle-owned `RoundTimer` cancellation tied to round IDs so simultaneous guesses, timeouts, and disconnects cannot corrupt state or finish a round twice.
- **Deployment-ready infrastructure**
  - Multi-stage non-root `.NET 10` `Dockerfile` (slim `.dockerignore`), `compose.yaml` with health checks, and `render.yaml` Blueprint for Render (free Docker Web Service + PostgreSQL 17).
  - Supports dynamic `PORT` binding, `DATABASE_URL` URI conversion (including `sslmode`), opt-in startup migrations (`Database__MigrateOnStartup=true`) for both `auth` and `history` schemas, `/health` liveness, and credential-safe `/health/ready` readiness checks.

---

## Project Directory Structure

```text
nt106.r12-draw_and_guess/
├── src/
│   ├── server/                         # ASP.NET Core composition root & Docker image
│   │   ├── configuration/
│   │   │   └── database-connection.cs  # postgres:// / DATABASE_URL URI normalizer
│   │   ├── endpoints/
│   │   │   └── history-endpoints.cs    # Authenticated /api/history routes
│   │   ├── hubs/
│   │   │   └── game-hub.cs             # SignalR GameHub (/hubs/game)
│   │   ├── notifications/
│   │   │   └── signalr-game-notifier.cs
│   │   ├── Properties/
│   │   │   └── launchSettings.json
│   │   ├── appsettings.json
│   │   ├── appsettings.Development.json
│   │   ├── Dockerfile
│   │   ├── Program.cs                  # PORT, proxy headers, rate limiter, JWT check, health
│   │   └── server.csproj
│   ├── contracts/                      # Shared interfaces, DTOs & events
│   │   ├── auth/
│   │   ├── gameplay/
│   │   ├── history/
│   │   ├── rooms/
│   │   ├── player-identity.cs
│   │   └── contracts.csproj
│   ├── modules/
│   │   ├── auth/                       # Registration, login, JWT, auth schema migrations
│   │   │   ├── implementation/
│   │   │   ├── migrations/
│   │   │   ├── auth-endpoints.cs
│   │   │   ├── auth-module.cs
│   │   │   ├── jwt-options.cs
│   │   │   └── auth.csproj
│   │   ├── rooms/                      # In-memory room lifecycle & snapshots
│   │   │   ├── implementation/
│   │   │   ├── rooms-module.cs
│   │   │   └── rooms.csproj
│   │   ├── gameplay/                   # Round engine, scoring, timers, word banks
│   │   │   ├── data/                   # words-en.txt (839), words-vi.txt (515)
│   │   │   ├── implementation/
│   │   │   ├── gameplay-module.cs
│   │   │   └── gameplay.csproj
│   │   └── history/                    # Channel, MatchWorker, history schema migrations
│   │       ├── implementation/
│   │       ├── migrations/
│   │       ├── assembly-info.cs
│   │       ├── history-module.cs
│   │       └── history.csproj
│   └── client/                         # WinForms desktop client (net10.0-windows)
│       ├── assets/                     # App icon, avatars, backgrounds
│       ├── controls/                   # Custom UI controls (drawing, chat, avatars, etc.)
│       ├── drawing/                    # DrawingBoard, DrawPanel, FloodFill
│       ├── forms/                      # FormAuth, FormHome, FormRoom, dialogs
│       ├── models/                     # Client-side payload & room models
│       ├── networking/                 # ServerApi (REST), GameConnection (SignalR), CanvasWire
│       ├── Properties/
│       ├── Resources/Fonts/            # Bundled .ttf fonts
│       ├── services/                   # Client service interfaces, helpers & mock services
│       ├── session/
│       ├── theme/                      # FontLoader & Theme
│       ├── usercontrols/               # Auth & Room user controls
│       ├── utils/
│       ├── Program.cs
│       └── client.csproj
├── tests/
│   ├── auth.tests/                     # Unit & Postgres integration tests (Testcontainers)
│   ├── client.tests/                   # WinForms & wire-encoding tests
│   ├── concurrency.tests/              # Race-condition & multi-server routing tests
│   ├── gameplay.tests/                 # Gameplay rules & scoring tests
│   ├── history.tests/                  # Worker, service & endpoint tests
│   ├── rooms.tests/                    # RoomManager & GameHub tests
│   └── server.tests/                   # Health & end-to-end SignalR hint tests
├── tools/
│   └── smoke-client/                   # Console SignalR Ping smoke client
├── compose.yaml                        # Local Docker Compose stack (server + Postgres 17)
├── render.yaml                         # Render Blueprint (free Docker service + Postgres 17)
├── .dockerignore
├── .env.example                        # Environment variable template for local Compose
├── .gitignore
├── draw-and-guess.sln
├── Draw & Guess.slnx
└── README.md
```
