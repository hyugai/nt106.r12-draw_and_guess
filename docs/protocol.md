# REST API

| Method | Endpoint | Request | Response |
| :--- | :--- | :--- | :--- |
| POST | /api/auth/register | RegisterRequest | AuthResult |
| POST | /api/auth/login | LoginRequest | AuthResult |
| GET | `/api/auth/google/config` | — | `GoogleSignInConfig` |
| POST | `/api/auth/google/login` | `GoogleLoginRequest` | `AuthResult` |
| GET | `/` | — | Public home page (HTML) |
| GET | `/privacy` | — | Privacy policy (HTML) |
| GET | `/api/history/matches?page=1&pageSize=20` | Bearer JWT | `MatchSummary[]` |
| GET | `/api/history/matches/{matchId}` | Bearer JWT | `MatchDetails` |
| GET | `/health` | — | Health status |
| GET | `/health/ready` | — | Health status including the database (503 when unavailable) |

## Google sign-in

Use HTTPS for remote servers. The desktop client permits HTTP for localhost and loopback IP addresses only during Google sign-in. The API checks the request scheme and host. A reverse proxy must set the forwarded scheme correctly and prevent direct access to the backend.

1. Fetch `GET /api/auth/google/config`. The response is `{"clientId":"<public client ID>"}` when available or `{"clientId":null}` if credentials are missing or the request uses remote HTTP.
2. Open Google in the system browser with `openid email profile`, state, nonce and an S256 PKCE challenge. The client checks state on its temporary `http://127.0.0.1:<port>/` callback. It stops listening on completion, cancellation or a five-minute timeout.
3. Send `POST /api/auth/google/login` as JSON with `{"code":"<code>","codeVerifier":"<verifier>","redirectUri":"http://127.0.0.1:5000/","nonce":"<nonce>"}`. Use the actual callback port and fresh values. The server exchanges the code and checks the signed ID token, issuer, audience, lifetime, nonce and subject.
4. A successful login returns HTTP 200 with `userId`, `username`, `accessToken`, `expiresAt` and `email` (null when the account has none; only sent to its own user). The game JWT authorizes history and SignalR. The Google subject maps to one account independently of any matching password-account email.

Missing configuration, invalid input, an insecure remote request or rejected credentials yield HTTP 400. A Google connection failure returns 502. The auth routes share the 30-requests-per-minute IP limit and return 429 when exhausted.

## History and authorization

The History list returns only matches played by the authenticated user, ordered by completion time descending with match ID as the tiebreaker. Pagination defaults to page 1 and 20 results per page. The service clamps `page` to 1–10,000 and `pageSize` to 1–100.

History requests with a missing or invalid bearer token or user ID return HTTP 401. Match details return HTTP 404 when the match does not exist or the caller did not play in it.

# SignalR client-to-server methods

Connect to `/hubs/game` with the JWT from Auth. `GetRooms` returns the current room list.

| Method | Payload |
| :--- | :--- |
| GetRooms | — |
| CreateRoom | CreateRoomRequest |
| JoinRoom | RoomId |
| LeaveRoom | RoomId |
| StartGame | RoomId |
| SendRoomChat | RoomId, Message (first 200 characters are kept) |
| SubmitGuess | RoomId, Guess |
| SubmitDrawing | RoomId, DrawingStroke |
| SubmitRoundGuess | RoomId, MatchId, RoundNumber, Guess |
| SubmitCanvasAction | RoomId, MatchId, RoundNumber, CanvasAction |

`CreateRoom` accepts a `name` of 1 to 64 characters, `maxPlayers` from 2 through 12, an optional `roundCount` from 3 through 10 and an optional `initialHintCount` from 0 through 3 (default 0). When `roundCount` is omitted, the server uses the number of players at match start. Each round starts with `initialHintCount` randomly revealed letters (capped at `min(3, letters - 1)`, so 3/2/1-letter words reveal at most 2/1/0 letters) and reveals 1 additional random letter every 20 seconds up to that same cap. A round requires at least three players. The server cancels an active match if a departure brings the room below that minimum.

The WinForms client sends completed canvas actions scoped to a match and round. Draw actions contain a tool, normalized points, an RGB hex color, and a width. Pen, line, rectangle, ellipse and fill use the same logical canvas. Undo removes the latest committed drawing action and clear empties the canvas. The server echoes accepted actions to the drawer and guessers in sequence. The sequence resets each round.

`SendRoomChat` works while the room has no active match. During a match the server rejects it, because free text could reveal the secret word.

When a call breaks a rule (for example the room is full), the server answers with a `HubException` whose message is Vietnamese text for the player. Other failures keep SignalR's generic message.

# SignalR server-to-client events

| Event | Receiver |
| :--- | :--- |
| RoomUpdated | Room members |
| RoomListUpdated | Connected clients |
| GameStarted | Room members |
| RoundStarted (includes the UTC deadline) | Room members |
| SecretWordAssigned | Drawer only |
| HintUpdated | Room members |
| DrawingReceived | Authorized room members |
| CanvasActionApplied | Room members |
| RoomChatReceived | Room members |
| GuessReceived | Room members |
| ScoreUpdated | Room members |
| RoundEnded | Room members |
| GameOver | Room members |
| MatchCancelled | Remaining room members |
