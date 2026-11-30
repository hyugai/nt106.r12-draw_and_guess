# REST
- Minimal APIs
- interact with `IAuthService`

```text
transport/ 
          └── auth-endpoint
```

# RPC (Remote Procedure Call)
- SignalR
- interact with `IRoomService`, `IGamePlayService`
```text
transport/ 
          └── game-hub
```

# DTOs (Data Transfer Objects)
- C# record
```text
shared/
       └──contracts/
                    ├── auth-dto
                    ├── room-dto
                    └── game-dto
```
