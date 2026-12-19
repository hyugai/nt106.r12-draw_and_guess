# Draw & Guess — NT106.R12

A real-time multiplayer drawing and guessing game built with C#, ASP.NET Core, SignalR, WinForms and PostgreSQL. The server follows a **modular monolith** architecture: separate business modules, one application process, one deployable server image.

> This README defines the intended team workflow and target repository structure. Some files and features may not exist yet. The examples assume .NET 10, Bash/Linux for server development, and Windows for WinForms development. Check the existing `.csproj` files before adding packages or creating duplicate projects.

## 1. Architecture overview

```mermaid
flowchart TD
    Client[WinForms clients] -->|HTTP / JSON| API[REST endpoints]
    Client <-->|SignalR / WebSocket| Hub[GameHub]
    subgraph Server[ASP.NET Core server — one process]
        API --> Auth[Auth]
        API --> History[History]
        API --> Rooms[Rooms]
        Hub --> Rooms
        Hub --> Gameplay[Gameplay]
        Gameplay -->|IRoomService| Rooms
        Gameplay -->|IMatchEventPublisher| Channel[In-memory Channel]
        Channel --> Worker[MatchWorker]
        Worker --> History
        Gameplay -->|IGameNotifier| Hub
    end
    Auth -->|auth schema| DB[(PostgreSQL)]
    History -->|history schema| DB
```

| Component | Responsibility | State |
| --- | --- | --- |
| Auth | Registration, login, password verification, identity and JWT issuance | PostgreSQL `auth.users` |
| Rooms | Room creation, membership, host, capacity, connection lifecycle | In memory |
| Gameplay | Round lifecycle, drawer rotation, secret words, guesses, drawing and scoring | In memory |
| History | Consume completed-match events, persist and query results | PostgreSQL `history.matches`, `history.match_players` |
| Contracts | Public interfaces, DTOs and cross-module events | None |
| Server | Composition root, HTTP endpoints, SignalR, authentication middleware | No business state |
| Client | WinForms screens, HTTP/SignalR adapters, local session | Client-side UI/session state |

Login and registration use awaited HTTP requests because the client needs the result immediately. Gameplay uses SignalR for real-time updates. At match completion, Gameplay publishes a snapshot through `IMatchEventPublisher`; History consumes it using `MatchWorker`. Gameplay does not wait for the SQL insert. A bounded channel can still introduce backpressure, and pending events can be lost during a crash.

## 2. Directory structure

The following is the **target structure**, using the repository's lowercase folders, kebab-case filenames and underscore-separated C# root namespace (`draw_and_guess`). Keep existing project names where they differ.

```text
nt106.r12-draw_and_guess/
├── src/
│   ├── server/
│   │   ├── endpoints/
│   │   │   ├── auth-endpoints.cs
│   │   │   ├── room-endpoints.cs
│   │   │   └── history-endpoints.cs
│   │   ├── hubs/
│   │   │   └── game-hub.cs
│   │   ├── notifications/
│   │   │   └── signalr-game-notifier.cs
│   │   ├── Program.cs
│   │   ├── Dockerfile
│   │   └── server.csproj
│   ├── contracts/
│   │   ├── auth/             # IAuthService, requests, AuthResult
│   │   ├── rooms/            # IRoomService, RoomSnapshot
│   │   ├── gameplay/         # IGameService, IGameNotifier, drawing DTOs
│   │   ├── history/          # MatchCompletedEvent, IMatchEventPublisher
│   │   ├── player-identity.cs
│   │   └── contracts.csproj
│   ├── modules/
│   │   ├── auth/
│   │   │   ├── implementation/ # user, auth-service, auth-db-context, jwt-token-service
│   │   │   ├── migrations/
│   │   │   ├── auth-module.cs
│   │   │   └── auth.csproj
│   │   ├── rooms/
│   │   │   ├── implementation/ # room, room-manager, room-player
│   │   │   ├── rooms-module.cs
│   │   │   └── rooms.csproj
│   │   ├── gameplay/
│   │   │   ├── implementation/ # game-service, round-engine, round-timer, score-calculator
│   │   │   ├── gameplay-module.cs
│   │   │   └── gameplay.csproj
│   │   └── history/
│   │       ├── implementation/ # match, match-player, history-db-context,
│   │       │                   # match-event-publisher, match-worker, history-service
│   │       ├── migrations/
│   │       ├── history-module.cs
│   │       └── history.csproj
│   └── client/                # WinForms (Windows)
│       ├── forms/
│       ├── networking/
│       └── session/
├── tests/
│   ├── auth.tests/
│   ├── rooms.tests/
│   ├── gameplay.tests/
│   ├── history.tests/
│   ├── server.tests/
│   └── concurrency.tests/
├── tools/
│   ├── smoke-client/
│   └── load-test-client/
├── docs/                      # Optional detailed design/protocol notes
├── compose.yaml
├── .dockerignore
├── .gitignore
├── .env.example
├── README.md
└── <solution>.sln             # Existing .sln or .slnx
```

### Dependency rules

```text
server ──> auth, rooms, gameplay, history, contracts
modules ──> contracts
client ──> wire DTOs / contracts (no server implementations)
contracts ──> no business modules
```

The server registers modules through `AddAuthModule()`, `AddRoomsModule()`, `AddGameplayModule()` and `AddHistoryModule()`. Do not create circular project references. If the shared contracts assembly is consumed by the client, it must remain free of server-only dependencies; split wire DTOs into a separate assembly if necessary.

## 3. Team ownership and branch workflow

The assignment follows the original group responsibilities, translated into concrete implementation ownership. P0 = required for the first playable release; P1 = reliability and completion; P2 = multi-server phase (required for the final project, not optional).

| Member | Branch | Main ownership |
| --- | --- | --- |
| Bùi Nguyễn Minh Nhật | `feature/gameplay` | Game logic, scoring, drawing and guessing |
| Võ Lê Lâm Huy | `feature/rooms` | Rooms, sockets/SignalR, real-time communication |
| Nguyễn Hoàng Anh | `feature/auth` | Data flow, registration, login, client session |
| Lê Gia Huy | `feature/history` | PostgreSQL, History, Docker, multi-server infrastructure |
| Võ Nguyễn Quốc Nam | `feature/concurrency` | Async processing, multithreading, timers, concurrent clients and multi-server tests |
| All members | Short-lived feature/fix branches | Security, data protection and load balancing |

### 3.1 `feature/auth` — Nguyễn Hoàng Anh

**Own:** `src/modules/auth/`, Auth endpoints, shared client networking/session and login/register forms.

Workflow:
1. Review `IAuthService`, `LoginRequest`, `RegisterRequest`, `AuthResult` with the team.
2. Implement the User entity and `AuthDbContext` using the `auth` schema; coordinate migration configuration with Gia Huy.
3. Implement registration, username uniqueness, secure password hashing, login and JWT issuance. Use the built-in password hasher, never store plaintext passwords.
4. Register services in `auth-module.cs` and wire thin REST endpoints. Coordinate JWT middleware and SignalR authorization changes with the server owner.
5. Implement client HTTP JSON requests, token storage, login/register UI and logout. Share authenticated identity through validated claims, not arbitrary client-supplied user IDs.
6. Add component tests and API integration tests; demonstrate registration → login → authenticated hub connection.

Tests: valid credentials, wrong password, nonexistent user, invalid input, duplicate username (including concurrent registration), valid/expired/tampered JWT, unauthorized hub connection. Use an isolated database for persistence tests.

Done when: a user can register, log in and connect to the authorized hub; invalid credentials never return a token; client handles failures without crashing.

### 3.2 `feature/rooms` — Võ Lê Lâm Huy

**Own:** `src/modules/rooms/`, GameHub transport and SignalR notifier adapter; lobby UI integration.

Workflow:
1. Review `IRoomService`, `RoomSnapshot`, room options and connection identifiers.
2. Implement private room state and room manager; return defensive snapshots instead of exposing dictionaries.
3. Implement create, list, join, leave, capacity, host permissions and room cleanup.
4. Register the long-lived room manager with an appropriate singleton lifetime; coordinate per-room synchronization with Quốc Nam.
5. Implement thin hub methods and SignalR group membership; broadcast room updates only after successful operations. Explicitly validate membership; SignalR groups are not an authorization boundary.
6. Implement disconnect/reconnect handling and coordinate membership changes with Gameplay.
7. Connect lobby UI to the agreed protocol; test with at least two clients.

Tests: valid join, missing/full room, duplicate join, unauthorized action, host departure, reconnect, simultaneous joins and group broadcasts.

Done when: two authenticated clients can join the same room, see consistent membership and receive relevant real-time updates.

### 3.3 `feature/gameplay` — Bùi Nguyễn Minh Nhật

**Own:** `src/modules/gameplay/` game rules, round state, scoring, drawing/guessing and game screen integration. Timer/synchronization files are owned by Quốc Nam.

Workflow:
1. Agree on game rules, round lifecycle, `IGameService`, drawing DTOs and notification contracts.
2. Implement state transitions (lobby/start → active round → round ended → next round or match completed).
3. Implement word selection, drawer rotation, guess validation and deterministic scoring.
4. Validate callers against room membership and current role. Send the secret word only to the drawer, never in public snapshots.
5. Integrate timer and synchronization components with Quốc Nam. Finalize a round/match exactly once; release state locks before slow external I/O.
6. Notify clients through `IGameNotifier`; coordinate hub mappings with Lâm Huy. Publish a defensive `MatchCompletedEvent` snapshot through `IMatchEventPublisher` without directly accessing History or SQL.
7. Write gameplay tests with fake Rooms, notifier and publisher implementations; integrate with the game UI.

Tests: correct/incorrect guesses, duplicate guesses, unauthorized drawing, score calculation, drawer rotation, round transition, final winner, one match-completed event, no secret-word disclosure.

Done when: players can finish a complete match with correct game state and results; the completion event contains all information History needs.

### 3.4 `feature/history` — Lê Gia Huy

**Own:** `src/modules/history/`, History endpoints, PostgreSQL/Docker infrastructure, composition root and multi-server routing.

Workflow:
1. Verify the existing server skeleton, Docker build, PostgreSQL health and connection configuration. Share working setup instructions before integration.
2. Define `history.Matches` and `history.MatchPlayers`; coordinate database naming and separate migration history tables with Auth.
3. Implement `HistoryDbContext`, migrations and transactional persistence. Keep username snapshots in history rather than joining Auth tables.
4. Implement `IMatchEventPublisher` using a shared singleton `Channel<MatchCompletedEvent>` and a hosted `MatchWorker`. Resolve scoped database services inside a scope for each event.
5. Handle failed inserts, bounded retries, cancellation and duplicate `MatchId` values. Document best-effort delivery and shutdown behavior; do not claim durable delivery from RAM.
6. Implement authenticated history queries and client history display integration.
7. Test database connectivity, event consumption and persistence. For multi-server, implement a room directory and room-based routing/load balancing with Quốc Nam after agreeing on the design.

Tests: SQL connectivity, valid event insert, transactional rollback, duplicate match event, transient database failure, history ownership/authorization, persisted history after restart, room routing across two servers.

Done when: completed matches are saved and retrievable, duplicate events do not create duplicate records, and the final deployment demonstrates multiple servers with correct room routing.

### 3.5 `feature/concurrency` — Võ Nguyễn Quốc Nam

**Own:** `round-timer.cs`, `game-synchronizer.cs` (or agreed equivalents), concurrency tests and load-test client. Coordinate changes to other implementation files with their owners.

Workflow:
1. Review state transition and mutation rules with Minh Nhật and Lâm Huy before coding.
2. Implement asynchronous round timers and cancellation using a lifecycle-owned token; no blocking sleeps or unmanaged threads per client.
3. Implement per-room synchronization using short locks or `SemaphoreSlim`; make compound updates atomic. A `ConcurrentDictionary` alone is insufficient.
4. Protect scoring, round completion, disconnect and timeout races. Keep timer callbacks associated with the correct round ID so stale timers cannot finish a newer round.
5. Build concurrent-client simulation and tests. Prefer deterministic coordination (`TaskCompletionSource`, barriers or a controllable clock) over timing guesses.
6. Measure latency, throughput and correctness under load; work with Gia Huy on multi-server validation and failure scenarios.

Tests: simultaneous guesses, timeout versus final guess, disconnect during transition, cancellation, parallel rooms, duplicate completion, load distribution and server failure/reconnect behavior.

Done when: simultaneous actions cannot corrupt state or complete a round twice; concurrency and multi-server tests produce reproducible results.

### 3.6 Shared responsibilities

| Area | Primary contributor | Team obligation |
| --- | --- | --- |
| Password security, JWT | Hoàng Anh | Never expose credentials/tokens |
| Room and hub authorization | Lâm Huy | Validate authenticated caller and membership |
| Game integrity | Minh Nhật | Reject illegal actions and cheating inputs |
| Database security, TLS, secrets | Gia Huy | Never commit `.env` or sensitive logs |
| Thread safety and load measurement | Quốc Nam | Test concurrent behavior |
| Load balancing | Gia Huy + Quốc Nam | All members validate feature compatibility |

UI ownership is assigned here by feature: Auth screens → Hoàng Anh; lobby → Lâm Huy; game → Minh Nhật; history → Gia Huy. This is a proposed allocation because the original assignment did not explicitly allocate UI work.

## 4. Getting started

Prerequisites: Git, matching .NET SDK, Docker Engine/Desktop with Compose v2; Windows with WinForms tooling for the desktop client. PostgreSQL container support depends on the host architecture and available resources.

```bash
git clone <repository-url>
cd nt106.r12-draw_and_guess
git switch dev

dotnet --version
docker compose version
```

If `dev` does not exist yet, the maintainer creates and pushes it from the approved foundation commit first.

Create a local `.env` with the Compose settings. Use a development database password and the output of `openssl rand -hex 32` as the JWT secret.

```dotenv
POSTGRES_DB=draw_and_guess
POSTGRES_USER=game
POSTGRES_PASSWORD=<local-password>
JWT_SECRET=<local-jwt-secret>
```

### Run the server locally

```bash
docker compose up -d postgres
dotnet tool restore
```

Configure the host process with the same local database and JWT settings before applying migrations or running the server. Compose passes its own environment to containers.

```bash
export ConnectionStrings__Default='Host=127.0.0.1;Port=5432;Database=draw_and_guess;Username=game;Password=<local-password>'
export Jwt__Key='<local-jwt-secret>'
export Jwt__Issuer='DrawGuess.Server'
export Jwt__Audience='DrawGuess.Client'

dotnet ef database update --project src/modules/auth/auth.csproj --startup-project src/server/server.csproj --context AuthDbContext
dotnet ef database update --project src/modules/history/history.csproj --startup-project src/server/server.csproj --context HistoryDbContext
dotnet watch --project src/server/server.csproj --urls http://localhost:8080
```

### Run the complete Docker stack

After applying both migrations, use Compose to run the server on port 8080.

```bash
docker compose up -d --build
docker compose ps
curl -i http://localhost:8080/health
curl -i http://localhost:8080/health/db
```

The server container connects to `postgres:5432`. To diagnose an unhealthy database, run `docker compose logs --tail=100 postgres`.

To test the authorized hub, set `DRAW_GUESS_ACCESS_TOKEN` to the token returned by `POST /api/auth/login` and run `dotnet run --project tools/smoke-client`.

### Run the desktop client

On Windows, run `dotnet run --project src/client/client.csproj`. By default, the client connects to the deployed Render server at `https://draw-and-guess-server-ty96.onrender.com` (no environment variable required). Because Render's free tier sleeps after 15 minutes of inactivity, the first request after idle may take up to ~60 seconds; the client HTTP timeout is set to 60 seconds to accommodate wake-up.

To connect to a local server (or another host), set `DRAW_GUESS_SERVER_URL` before launching the client (and restart the app if it is already running):

**PowerShell:**
```powershell
$env:DRAW_GUESS_SERVER_URL = "http://localhost:8080"
dotnet run --project src/client/client.csproj
```

**CMD:**
```cmd
set DRAW_GUESS_SERVER_URL=http://localhost:8080
dotnet run --project src\client\client.csproj
```

*(For a persistent Windows user setting, run `setx DRAW_GUESS_SERVER_URL "http://localhost:8080"` and open a new terminal.)*

Sign in, create or select a room, and share its copyable ID. Each round needs at least three connected players. If a departure brings the room below three, the server cancels the match and returns the remaining players to the room. Use **Lịch sử trận đấu** in the lobby to open completed results.

## 5. Git workflow — how to add a feature

`main` is the stable release branch; `dev` is the integration branch. The five assigned feature branches are the initial implementation branches, not permanent parallel versions of the application. Merge them through reviewed pull requests, then use short-lived feature/fix branches from the latest `dev`.

```mermaid
flowchart LR
    A[Latest dev] --> B[Feature branch]
    B --> C[Implement small change]
    C --> D[Build and test]
    D --> E[Commit and push]
    E --> F[Pull request to dev]
    F --> G[Review and integration tests]
    G --> H[Merge dev]
    H --> I[Release to main after full validation]
```

### Example: implement login on `feature/auth`

```bash
git switch dev
git pull --ff-only origin dev
git switch -c feature/auth
```

If the branch already exists remotely, use `git switch --track origin/feature/auth` instead (or switch to the existing local branch). Do not recreate it.

1. Read the task's acceptance criteria and existing contracts. Discuss changes to shared contracts before implementation.
2. Add a failing test for the desired behavior where practical. Use the module test project and Arrange–Act–Assert.
3. Implement business logic in the owning module's `implementation/` directory using `internal` classes.
4. Register required dependencies in the module registration class. Select correct lifetimes; never inject a scoped DbContext into a singleton or hosted worker directly.
5. Add/update a thin endpoint or hub adapter if the feature is exposed to clients. Coordinate edits to shared transport files with the owner.
6. Implement the client adapter/UI behavior if needed. Handle errors without exposing server internals.
7. Run targeted tests, server build and all existing backend tests. Update this README if a protocol or setup convention changes.
8. Review the diff and commit only relevant files.

```bash
dotnet build src/server/server.csproj
dotnet test tests/auth.tests
git status
git diff
git add <changed-files>
git commit -m "feat(auth): implement username and password login"
git push -u origin feature/auth
```

Open a pull request targeting **dev**, not main. Before merging, incorporate changes from dev:

```bash
git fetch origin
git merge origin/dev
# Resolve conflicts with the relevant module owner, then rerun tests.
git push
```

Use `git merge` for shared feature branches to avoid rewriting teammates' history. Never force-push a shared branch without agreement. For subsequent work, create a new branch such as `feature/auth-login-validation` or `fix/gameplay-duplicate-score` from the updated dev branch.

### Pull request template

```markdown
## Summary
- What changed and why?

## Related task
- Module / task ID:

## Contract and migration changes
- None, or describe the change and affected owners.

## Testing
- Commands executed:
- Results:
- Manual verification (if relevant):

## Checklist
- [ ] Builds successfully
- [ ] Relevant tests pass
- [ ] Module boundaries respected
- [ ] No credentials or sensitive data committed
- [ ] Shared contract changes reviewed by affected owners
```

## 6. Feature implementation rules

1. **Public contracts:** communicate across modules through interfaces/DTOs/events. Use `internal sealed class` for non-public implementations. The folder/namespace is `implementation`, not the C# keyword `internal`; namespace naming alone does not enforce access restrictions.
2. **Data ownership:** only Auth accesses Auth tables, only History accesses History tables. No cross-module SQL joins or direct mutable state access.
3. **Side effects:** use `Channel<T>` for best-effort asynchronous match persistence. Await essential operations such as registration and login. A channel is not a durable broker or automatic broadcast bus.
4. **Thin transport:** endpoints and hub methods extract identity, validate transport input, delegate to a module and translate the result. Game timers must not depend on a live hub invocation. Use a notifier adapter for server-initiated notifications; avoid double broadcasting.
5. **Concurrency:** serialize compound mutations per room; create defensive snapshots while state is protected. Avoid holding locks across database/network I/O. Coordinate notification ordering when publishing outside a lock.
6. **Security:** derive caller identity from validated claims, authorize actions in the owning module, validate drawing/message sizes, protect passwords and signing keys, and use HTTPS/WSS outside controlled local development.
7. **Keep it simple:** no additional service, event bus or framework without a concrete requirement. Add abstractions when they define a real boundary or make meaningful tests possible.

### Example: adding a module service

```csharp
// contracts/auth — use the existing interface, do not duplicate it.
public interface IAuthService
{
    Task<AuthResult?> LoginAsync(LoginRequest request,
        CancellationToken ct = default);
}
```

```csharp
// modules/auth/implementation — illustrative implementation signature.
namespace auth.implementation;

internal sealed class AuthService : IAuthService
{
    // Implement the agreed contract using Auth-owned dependencies.
}
```

The second snippet is intentionally a skeleton, not compilable until the interface methods are implemented. Preserve all existing interface methods (including registration).

```csharp
// auth-module.cs — inside AddAuthModule(...)
services.AddScoped<IAuthService, AuthService>();
```

```csharp
// server/endpoints — inside the endpoint mapping method
app.MapPost("/api/auth/login", async (
    LoginRequest request, IAuthService auth, CancellationToken ct) =>
{
    var result = await auth.LoginAsync(request, ct);
    return result is null ? Results.Unauthorized() : Results.Ok(result);
});
```

Use the real contract signatures and namespaces in the repository. The endpoint does not access PostgreSQL or verify password hashes itself.

## 7. Testing workflow

Use xUnit. Test behavior at the smallest useful level, then verify integration across boundaries.

| Level | Scope | Dependencies | Examples |
| --- | --- | --- | --- |
| Unit | Pure logic or a service with test doubles | No real database/network | Score calculation, guess rules |
| Component integration | A module and its real persistence/worker | Isolated test database or channel | Login with stored hash, match insert |
| Server integration | HTTP pipeline, DI, authentication and routing | `WebApplicationFactory<Program>`; isolated infrastructure as needed | `/health`, login status, protected routes |
| End-to-end / load | Real deployed server and clients | Docker test stack | Multiple clients, reconnect, complete match, multi-server routing |

### Run tests

```bash
dotnet test tests/auth.tests
dotnet test tests/rooms.tests
dotnet test tests/gameplay.tests
dotnet test tests/history.tests
dotnet test tests/server.tests
```

Run the backend suite with `dotnet test draw-and-guess.sln`. For the PostgreSQL-backed History tests, set `HISTORY_TEST_CONNECTION_STRING` to a disposable test database. On Windows, run the WinForms tests with `dotnet test tests/client.tests/client.tests.csproj`.

### Example unit test

Use the actual scoring rules and class signature agreed by the team; the following illustrates the test structure, not an existing API.

```csharp
[Fact]
public void CorrectGuess_AwardsExpectedPoints()
{
    // Arrange
    const int expected = 100; // Example rule only
    // Act: invoke the real score calculator
    // Assert: compare actual points with expected
}
```

A test with no assertion is not a finished test. Replace the placeholder with a real call and assertion before committing.

### Example server integration test (usable with the existing health route)

`tests/server.tests/health-tests.cs`:

```csharp
using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public sealed class HealthTests
{
    [Fact]
    public async Task Health_ReturnsOk()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
```

The server must map `/health` before `app.Run()` and expose `public partial class Program { }` after the top-level statements. Reference `server.csproj` and use a compatible `Microsoft.AspNetCore.Mvc.Testing` version. This test creates its own host; it does not call the Docker server. If startup performs migrations or requires DB/JWT dependencies, supply isolated test configuration or replace those dependencies in a custom factory.

### Internal class testing

Keep production classes internal. If direct access is necessary, add a friend assembly declaration inside the owning module:

```csharp
using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("gameplay.tests")]
```

Replace `gameplay.tests` with the actual test assembly name (which may differ from the folder/project name). Prefer testing through public module contracts where practical.

### Database and asynchronous tests

- Never point automated tests at a shared development or production database. Use a dedicated test PostgreSQL database/container or a disposable instance. SQLite in-memory is useful for some component tests but cannot validate PostgreSQL-specific semantics.
- Use unique IDs and isolated test state; clean up only resources created by the test.
- When testing the worker, assert eventual persisted data with a bounded timeout or completion signal, not an arbitrary `Task.Delay` followed by an assumption. Test duplicate events and failure paths.
- When testing concurrency, use controlled overlapping operations and assert invariants (one completion event, no duplicate points, valid membership).
- Do not leave placeholder tests that pass without verifying behavior.

## 8. Proposed client-server protocol

Confirm method names, signatures, payloads and errors with owners before implementing. This table is the initial agreement, not a claim that every endpoint already exists.

| REST method | Route | Owner |
| --- | --- | --- |
| POST | `/api/auth/register` | Auth |
| POST | `/api/auth/login` | Auth |
| GET | `/api/history/matches?page=1&pageSize=20` | History |
| GET | `/api/history/matches/{matchId}` | History |
| GET | `/health` | Server |
| GET | `/health/db` (development diagnostic) | Infrastructure |

SignalR endpoint: `/hubs/game`.

| Client invokes | Server sends | Owner |
| --- | --- | --- |
| `GetRooms`, `CreateRoom`, `JoinRoom`, `LeaveRoom` | `RoomUpdated`, `RoomListUpdated` | Rooms |
| `StartGame` | `GameStarted`, `RoundStarted`, `SecretWordAssigned` (drawer only) | Gameplay |
| `SubmitDrawing` | `DrawingReceived` | Gameplay / transport |
| `SubmitGuess` | `GuessReceived` (safe payload), `ScoreUpdated` | Gameplay |
| Round timeout / completion (server-driven) | `RoundEnded`, `RoundStarted` or `GameOver` | Gameplay / concurrency |

Login failure should return 401; invalid registration should return 400, duplicate usernames 409 if the Auth result contract distinguishes them. The existing nullable `AuthResult` alone cannot distinguish duplicate registration from other validation failures; agree on a typed failure result before implementing differentiated statuses.

## 9. Integration and multi-server workflow

| Milestone | Verification | Owners |
| --- | --- | --- |
| M0 Foundation | Build, `/health`, SQL connectivity, SignalR ping, agreed contracts | Gia Huy + team |
| M1 Parallel development | Auth, Rooms, Gameplay, History and concurrency tests | Each owner |
| M2 First playable game | Register → login → create/join room → play → GameOver → saved history | All |
| M3 Reliability | Disconnect/reconnect, simultaneous actions, database errors, security checks | All |
| M4 Multiple servers | Two server instances, room allocation, correct routing, load distribution measurements | Gia Huy + Quốc Nam, all validate |

One Docker server container contains all four modules; PostgreSQL runs in a separate container. Restarting the server loses active rooms, rounds and pending channel events, but successfully committed database records persist in the volume.

For the final multi-server requirement, the proposed approach is room-based allocation: all players in a room connect to its owning server. Maintain a shared room directory, server health and consistent JWT signing/validation settings. Route reconnects to the owning server. Different rooms can run on different servers. A generic round-robin proxy or sticky sessions alone do not guarantee that all players joining a room reach its owner. A SignalR backplane alone also does not share game state. Confirm whether the lecturer requires cross-server participation within one room; that would require a more advanced state coordination design. Active-room failover is not guaranteed by the proposed in-memory model.

## 10. Definition of Done

- [ ] Feature satisfies its agreed acceptance criteria.
- [ ] Backend build succeeds and relevant tests pass.
- [ ] Negative cases, authorization and concurrent behavior are tested where applicable.
- [ ] No direct access to another module's implementation or tables.
- [ ] No sensitive data or hardcoded secrets committed.
- [ ] Database migrations and protocol changes are documented and reviewed.
- [ ] Client integration verified for user-facing functionality.
- [ ] Pull request reviewed and merged into `dev`.

Only release to `main` after the integrated system passes the agreed end-to-end checks.
