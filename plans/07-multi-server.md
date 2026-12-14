# Phase 7 — Multi-server architecture

## Step 31. Understand scaling

The Rooms and Gameplay modules on this branch are registration stubs. The deployment design assumes their active room and game state will live in memory. Random round-robin request routing can send players in the same room to different servers. Sticky sessions or a SignalR backplane alone do not share game state. Use one authoritative server per room.

```mermaid
flowchart TD
    C[WinForms Clients] --> A[Room Allocator]
    A --> S1[Server 1: Room A and B]
    A --> S2[Server 2: Room C and D]
    S1 --> DB[Shared PostgreSQL: Auth and History]
    S2 --> DB
```

## Step 32. Deploy two instances

Replace the existing single server service for this demonstration; retain PostgreSQL and volumes. Apply migrations once before starting replicas.
```yaml
services:
  server-1:
    build:
      context: .
      dockerfile: src/server/Dockerfile
    ports:
      - "8081:8080"
    environment:
      ASPNETCORE_HTTP_PORTS: 8080
      Server__Id: server-1
      Server__PublicUrl: http://localhost:8081
      ConnectionStrings__Default: >-
        Host=postgres;Port=5432;Database=${POSTGRES_DB};Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD};
      Jwt__Key: ${JWT_SECRET}
      Jwt__Issuer: DrawGuess.Server
      Jwt__Audience: DrawGuess.Client
    depends_on:
      postgres:
        condition: service_healthy
  server-2:
    build:
      context: .
      dockerfile: src/server/Dockerfile
    ports:
      - "8082:8080"
    environment:
      ASPNETCORE_HTTP_PORTS: 8080
      Server__Id: server-2
      Server__PublicUrl: http://localhost:8082
      ConnectionStrings__Default: >-
        Host=postgres;Port=5432;Database=${POSTGRES_DB};Username=${POSTGRES_USER};Password=${POSTGRES_PASSWORD};
      Jwt__Key: ${JWT_SECRET}
      Jwt__Issuer: DrawGuess.Server
      Jwt__Audience: DrawGuess.Client
    depends_on:
      postgres:
        condition: service_healthy
```
Use reachable host addresses for remote clients instead of localhost. Share JWT signing key, issuer and audience.
```bash
docker compose up -d --build postgres server-1 server-2
curl http://localhost:8081/health
curl http://localhost:8082/health
```
Add server identity to health endpoint (replace existing mapping):
```csharp
app.MapGet("/health", (IConfiguration configuration) => Results.Ok(new
{
    Status = "Healthy", ServerId = configuration["Server:Id"], Timestamp = DateTimeOffset.UtcNow
}));
```

## Step 33. Design registry

```text
src/contracts/allocation/
src/infrastructure/allocation/
├── server-registry.cs
├── room-directory.cs
├── room-allocator.cs
└── heartbeat-worker.cs
```
Registry: ServerId, PublicUrl, InternalUrl, ActiveRooms, ActivePlayers, LastHeartbeat, Status. Room directory maps RoomId to OwnerServerId. Start with one centralized allocator and configured server list; later persist shared metadata in Redis or a dedicated PostgreSQL allocation schema, not History.

## Step 34. Define contracts

```csharp
public sealed record ServerNode(string ServerId, string PublicUrl, int ActiveRooms,
    int ActivePlayers, DateTimeOffset LastHeartbeat);
public sealed record RoomLocation(Guid RoomId, string ServerId, string PublicUrl);
public interface IRoomAllocator
{
    Task<RoomLocation> CreateRoomAsync(CancellationToken ct = default);
    Task<RoomLocation?> LocateRoomAsync(Guid roomId, CancellationToken ct = default);
}
```
Actual creation request must carry authenticated host identity and room settings through agreed Rooms contracts.

## Step 35. Implement load balancing

| Policy | Behavior |
|---|---|
| Round robin | Alternate new rooms |
| Least rooms | Fewest rooms |
| Least players (recommended) | Fewest active players |
| Weighted load | Consider capacity and load |

```csharp
public static ServerNode? SelectServer(IEnumerable<ServerNode> servers)
{
    var cutoff = DateTimeOffset.UtcNow.AddSeconds(-15);
    return servers.Where(s => s.LastHeartbeat >= cutoff)
        .OrderBy(s => s.ActivePlayers).ThenBy(s => s.ActiveRooms)
        .ThenBy(s => s.ServerId).FirstOrDefault();
}
```
Only new rooms are balanced. Existing rooms remain on their owner. Reserve capacity atomically in actual implementation.

## Step 36. Allocation flow

```mermaid
sequenceDiagram
    participant C as Client
    participant A as Allocator
    participant R as Room Directory
    participant S as Selected Server
    C->>A: Create room
    A->>R: Find healthy server
    R-->>A: Server 2
    A->>S: Create room via Rooms service
    S-->>A: RoomId
    A->>R: Register ownership
    A-->>C: RoomId + Server URL
    C->>S: Connect SignalR and join
```
```mermaid
sequenceDiagram
    participant C as Client
    participant A as Allocator
    participant R as Room Directory
    participant S as Server 2
    C->>A: Locate RoomId
    A->>R: Lookup owner
    R-->>A: Server 2
    A-->>C: Server URL
    C->>S: Connect SignalR and join
```
Coordinate with Lâm Huy (Rooms), Hoàng Anh (client networking), Quốc Nam (concurrency and monitoring). Protect allocation and internal endpoints; make room creation idempotent and capacity reservation atomic.

## Step 37. Heartbeat monitoring

Suggested interval: 5 seconds; unhealthy threshold: 15 seconds; primary load metric: active players; secondary: rooms. Stop allocating to unhealthy servers, mark rooms unavailable, notify clients and expire stale records. Active games are lost on crash without checkpointing or replication. Do not claim automatic recovery.

## Step 38. Multi-server tests

- [ ] New rooms distributed across servers
- [ ] Same-room players connect to same server
- [ ] Different rooms operate independently
- [ ] Both servers persist to shared PostgreSQL
- [ ] Stopping server 1 directs new rooms to server 2
- [ ] Failed room returns unavailable message
- [ ] Restarted server becomes eligible again
- [ ] Simultaneous creates preserve capacity and ownership

Measure load and concurrent client handling with Quốc Nam. This phase is an architectural implementation guide, not a complete allocator implementation.
