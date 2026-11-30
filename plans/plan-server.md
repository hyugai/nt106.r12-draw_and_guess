# software design

## client-server
- server: authoritative host
    - validate guesses
    - manage timers
    - broadcasting strokes

- stateful client
    - render canvas
    - capture user input

## modular monolith
- `modules` means `borders`
### rule 1: communicate through public contracts among modules (I...Service)
- auth: IAuthService
    - auth-service
    - user-repository

- rooms: IRoomService
    - room-manager
    - game-room

- gameplay: IGamePlayService
    - round-engine
    - guess-evaluator
    - word-bank

### rule 2: strict data ownership (no cross-module SQL joins)
- auth owns `USERS`

### rule 3: use in-memory events (Channel<T>) for side effects

### rule 4: keep the transport layer (GameHub & endpoints) thin

## layered/n-tier
- presentation/transport layer
- business/application layer
- data access layer (DAL)

## event-driven
- event (immutable fact)
- event producer
- event channel/bus
- event consumer
