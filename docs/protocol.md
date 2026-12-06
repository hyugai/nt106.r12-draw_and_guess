# REST API

| Method | Endpoint | Request | Response |
| :--- | :--- | :--- | :--- |
| POST | /api/auth/register | RegisterRequest | AuthResult |
| POST | /api/auth/login | LoginRequest | AuthResult |
| GET| /api/rooms | — | RoomSnapshot[] |
| GET| /api/history/me | — | MatchHistory[] |
| GET| /health | — | Health status |

# SignalR client-to-server methods

| Method | Payload |
| :--- | :--- |
| CreateRoom | CreateRoomRequest |
| JoinRoom | RoomId |
| LeaveRoom | RoomId |
| StartGame | RoomId |
| SubmitGuess | RoomId, Guess |
| Draw | RoomId, DrawingStroke |

# SignalR server-to-client events

| Event | Receiver |
| :--- | :--- |
| RoomUpdated | Room members |
| GameStarted | Room members |
| RoundStarted | Room members |
| SecretWordAssigned | Drawer only |
| DrawingReceived | Authorized room members |
| ScoreUpdated | Room members |
| RoundEnded | Room members |
| GameOver | Room members |

# Auth

| Endpoint | Body | Success | Errors |
| :--- | :--- | :--- | :--- |
| POST /api/auth/register | `{ "username", "password", "email"? }` | 200 `AuthResult` | 400 invalid input, 409 username taken (ProblemDetails) |
| POST /api/auth/login | `{ "username", "password" }` | 200 `AuthResult` | 400 missing body, 401 wrong username or password |

`AuthResult` = `{ "userId", "username", "accessToken", "expiresAt" }`. The token is a JWT (HS256, lifetime `Jwt:ExpiresMinutes`, default 60) with claims `sub` = user id and `unique_name` = username.

Rules: username 4–20 characters `[A-Za-z_][A-Za-z0-9_]*` (unique, case-insensitive); password 6–128 characters with an upper-case letter and a digit, no whitespace; email optional, at most 100 characters.

The hub `/hubs/game` requires a valid token. HTTP clients send `Authorization: Bearer <token>`; SignalR clients set `AccessTokenProvider` (sent as `?access_token=` for WebSockets). Missing, expired or tampered tokens get 401.
