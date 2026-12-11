# REST API

| Method | Endpoint | Request | Response |
| :--- | :--- | :--- | :--- |
| POST | /api/auth/register | RegisterRequest | AuthResult |
| POST | /api/auth/login | LoginRequest | AuthResult |
| GET| /api/rooms | — | RoomSnapshot[] |
| GET | `/api/history/matches?page=1&pageSize=20` | Bearer JWT | `MatchSummary[]` |
| GET | `/api/history/matches/{matchId}` | Bearer JWT | `MatchDetails` |
| GET| /health | — | Health status |

The History list returns only matches played by the authenticated user, ordered by completion time descending with match ID as the tiebreaker. Pagination defaults to page 1 and 20 results per page. The service clamps `page` to 1–10,000 and `pageSize` to 1–100.

History requests with a missing or invalid bearer token or user ID return HTTP 401. Match details return HTTP 404 when the match does not exist or the caller did not play in it.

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
