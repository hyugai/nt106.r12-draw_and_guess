# Client Unit Tests (`tests/client.tests`)

Unit tests for the Draw & Guess WinForms client (`src/client/client.csproj`), built with **xUnit** targeting `net10.0-windows`.

## Prerequisites

- .NET 10 SDK (`net10.0-windows` workload/targeting pack on Windows)
- `src/client/client.csproj`

## How to Run

From the repository root:

```powershell
dotnet test tests/client.tests/client.tests.csproj
```

Or without restoring (after initial restore):

```powershell
dotnet test tests/client.tests/client.tests.csproj --no-restore
```

## Test Structure & Coverage

| Test File | Target Class / Area | What Is Covered |
| --- | --- | --- |
| `WordHintGeneratorTests.cs` | `Draw___Guess.Services.WordHintGenerator` | `ClampHintLevel` bounds, `GetWordLengths` multi-word splitting & Unicode FormC normalization, `GenerateHintDisplay` masking at hint levels 0–3, single-letter/short-word anti-leak guard, seeded determinism, special-character fallback |
| `IconPoolManagerTests.cs` | `Draw___Guess.Services.IconPoolManager` | Pool size validation, default pool size (16), unique icon allocation excluding used indices, fallback background color when pool is exhausted, `GetAvailableIcons` |
| `MockAuthServiceTests.cs` | `Draw___Guess.Services.MockAuthService` | `LoginAsync` (seeded accounts, trimming, case-insensitivity, invalid inputs), `RegisterAsync` (new user flow, duplicate/invalid rejection), `SendOtpAsync`, `ResetPasswordAsync` |
| `HttpAuthServiceTests.cs` | `Draw___Guess.Networking.HttpAuthService` | Request path/JSON body for `/api/auth/login` and `/api/auth/register`, parsing `AuthResult` into `AuthSession`, 401/400/409/404 messages (server `detail` shown as-is), unreachable server and timeout, OTP not supported, `ResolveServerUrl` |
| `SessionStoreTests.cs` | `Draw___Guess.Session.SessionStore` | "Remember me" save/restore (DPAPI-encrypted, no plain token on disk), memory-only sign-in, sign-out clears file, expired or corrupt file is discarded |
| `MockRoomServiceTests.cs` | `Draw___Guess.Services.MockRoomService` | `SetLocalPlayer` (self/host flags, blank-name fallback, `PlayersChanged`), `JoinPlayer` (distinct icon allocation, duplicate rejection), `RemovePlayer`, `LeaveRoom`, `CreateRoomAsync` (6-char room code), `JoinRoomAsync` (code validation & system chat event) |
| `MockGameServiceTests.cs` | `Draw___Guess.Services.MockGameService` | `SendStroke` event dispatch, `StartRoundAsync` role-specific payloads (`DrawerRoundStarted` vs `GuesserRoundStarted`), `CreateRoundStartPayloadForRole` anti-leak verification, `OnlyCustomWords` pool selection, `SubmitGuessAsync` case/whitespace/Unicode normalization |
| `GameModelsAndPayloadsTests.cs` | `Draw___Guess.Services` & `Draw___Guess.Models` & `Draw___Guess.Controls.Stroke` | Default values for `RoomSettings`, `RoomInfo`, `Draw___Guess.Models.PlayerInfo`, `Stroke`, `DrawStrokePayload`, `DrawTool` enum values, and JSON property names for `DrawerRoundStartPayload` / `GuesserRoundStartPayload` |
