# Phase 8 — Security and final integration

## Step 39. Protect credentials

The checkout already ignores `.env` and `.env.*`. To track a template, add this exception after the `.env.*` rule in `.gitignore`.
```gitignore
!.env.example
```
`.env.example`:
```dotenv
POSTGRES_DB=draw_and_guess
POSTGRES_USER=game
POSTGRES_PASSWORD=CHANGE_ME
JWT_SECRET=CHANGE_ME
```
Generate secrets using `openssl rand -hex 32`. Never commit actual passwords or signing keys. Development database port: `127.0.0.1:5432:5432`; remove published port in deployment if only containers need access.

## Step 40. Secure transport and database access

```mermaid
flowchart TD
    C[WinForms client] -->|HTTPS / WSS| P[Reverse proxy]
    P --> S[ASP.NET Core servers: JWT and authorization]
    S --> D[PostgreSQL: private network]
```
Local HTTP is fine for local development; use encrypted transport for deployment. Separate migration and application roles; PostgreSQL's initial POSTGRES_USER has elevated privileges and should not serve as an unrestricted production application account.

## Step 41. Review boundaries

- [ ] Modules communicate through public interfaces and DTOs.
- [ ] Implementation classes are internal.
- [ ] Auth and History own separate data.
- [ ] No cross-module SQL joins.
- [ ] HTTP endpoints and SignalR hubs remain thin.
- [ ] Gameplay publishes match completion asynchronously.
- [ ] Per-room synchronization protects state.
- [ ] Each active room has one authoritative server.
- [ ] Server validates protected actions.

## Step 42. End-to-end test

```mermaid
flowchart TD
    A[Start database and servers] --> B[Register and login]
    B --> C[Create room via allocator]
    C --> D[Connect clients to owning server]
    D --> E[Start game]
    E --> F[Draw and guess]
    F --> G[Complete match]
    G --> H[Show final results]
    G --> I[Publish event]
    I --> J[Persist in PostgreSQL]
    J --> K[Retrieve history]
    K --> L[Restart and verify data]
```

| Evidence | Report purpose |
|---|---|
| Database ERD and table screenshots | Database design and implementation |
| Worker logs | Async processing |
| REST requests/responses | Data flow |
| Multiple clients | Multi-client communication |
| Multiple containers | Multi-server deployment |
| Allocation logs | Load balancing |
| Automated test results | Correctness |
| Latency and throughput | Efficiency |
| History UI screenshots | UI/UX |

## Git milestones

| Milestone | Commit |
|---|---|
| Database | feat(history): add PostgreSQL entities and migrations |
| Events | feat(history): persist completed matches asynchronously |
| Query service | feat(history): implement history query service |
| API | feat(api): expose authenticated history endpoints |
| Tests | test(history): add persistence and integration tests |
| UI | feat(client): implement match results and history UI |
| Multi-server | feat(infra): implement room-based server allocation |
| Security | chore(security): harden deployment configuration |

Use `feature/history` for the backend and UI. Review and test it before merging into `dev`, then create `feature/multi-server` from the updated `dev`.

## Assumptions and limitations

These notes are adapted from the preceding implementation guide, not verified against the actual repository. Namespaces, project paths, packages and JWT claims may need adjustment. Code examples are uncompiled. Multi-server is an architectural plan, not a production-ready allocator. The in-memory event channel provides best-effort delivery only. Prioritize Steps 4–16 once infrastructure works.
