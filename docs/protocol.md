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
