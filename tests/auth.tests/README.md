# auth.tests — Kiểm thử module Auth

Người phụ trách: **Nguyễn Hoàng Anh** (`feature/auth`).

Kiểm thử `src/modules/auth`: kiểm tra dữ liệu đầu vào, băm mật khẩu, đăng ký, đăng nhập, phát và kiểm tra JWT, cùng các endpoint mật khẩu và Google trong `/api/auth`.

Các test HTTP trong dự án này không dùng server thật (`src/server`). Thay vào đó, `support/auth-test-host.cs` dựng một web host nhỏ trong bộ nhớ, cấu hình giống server: `AddAuthModule()` + `MapAuthEndpoints()`, thêm route `/protected` và `/hubs/test` có `RequireAuthorization()` để đóng vai game hub.

## Cấu trúc

```text
tests/auth.tests/
├── unit/                           # Không cần Docker hay database
│   ├── auth-validator-tests.cs     # Luật username / mật khẩu / email
│   ├── jwt-token-service-tests.cs  # Token hợp lệ, hết hạn, bị sửa, sai key
│   ├── auth-service-input-tests.cs # Input sai bị từ chối trước khi chạm DB
│   ├── auth-endpoint-tests.cs      # HTTP 400/401 và xác thực Bearer / ?access_token=
│   └── google-auth-tests.cs        # Đổi mã Google, kiểm tra ID token, đặt tên tài khoản
├── integration/                    # Cần Docker (Testcontainers PostgreSQL)
│   ├── postgres-fixture.cs         # 1 container cho cả collection, mỗi test 1 DB riêng
│   ├── auth-service-tests.cs       # Đăng ký / đăng nhập với PostgreSQL thật
│   ├── google-auth-service-tests.cs # Tạo / dùng lại tài khoản Google
│   └── auth-api-tests.cs           # HTTP 200/409/401 và luồng đăng ký → đăng nhập → gọi route có bảo vệ
└── support/
    ├── test-settings.cs            # Cấu hình JWT giả + dựng DI giống server
    ├── fake-google.cs              # Google giả, tự ký ID token, không cần mạng
    └── auth-test-host.cs           # Web host trong bộ nhớ (TestServer)
```

## Cách chạy

```bash
# Chỉ unit test (nhanh, không cần Docker)
dotnet test tests/auth.tests --filter "Category!=Integration"

# Toàn bộ, gồm integration test (Docker Desktop phải đang chạy)
dotnet test tests/auth.tests
```

Integration test tự bật container `postgres:17-alpine`, tạo database tên ngẫu nhiên cho mỗi test, chạy migration rồi xóa container khi xong.
Chúng **không bao giờ** dùng database dev chung hay `.env`. Nếu Docker không chạy, các test này báo lỗi kết nối Docker; unit test vẫn chạy bình thường.

## Các trường hợp được kiểm thử

| Nhóm | Trường hợp | File |
| --- | --- | --- |
| Validator | Username 4–20 ký tự, chỉ chữ/số/`_`, không bắt đầu bằng số | `auth-validator-tests.cs` |
| Validator | Mật khẩu 6–128 ký tự, có chữ in hoa + chữ số, không khoảng trắng | `auth-validator-tests.cs` |
| Validator | Email tùy chọn, ≤ 100 ký tự, đúng định dạng | `auth-validator-tests.cs` |
| JWT | Token hợp lệ, chứa `sub` (UserId) và `unique_name` (Username) | `jwt-token-service-tests.cs` |
| JWT | Token hết hạn / bị sửa payload / ký bằng key khác bị từ chối | `jwt-token-service-tests.cs`, `auth-endpoint-tests.cs` |
| JWT | Token qua `?access_token=` chỉ được nhận trên đường dẫn `/hubs/...` (SignalR) | `auth-endpoint-tests.cs` |
| JWT | Thiếu `Jwt:Key`: server vẫn chạy, route ẩn danh vẫn chạy, mọi token bị từ chối | `auth-endpoint-tests.cs` |
| Input | Đăng ký input sai → `InvalidInput` / HTTP 400, không truy cập DB | `auth-service-input-tests.cs`, `auth-endpoint-tests.cs` |
| Input | Đăng nhập thiếu hoặc quá dài → `null` / HTTP 401, không truy cập DB | `auth-service-input-tests.cs`, `auth-endpoint-tests.cs` |
| DB | Đăng ký hợp lệ → có token (HTTP 200), lưu đúng email | `auth-service-tests.cs`, `auth-api-tests.cs` |
| DB | Mật khẩu không được lưu dạng thô | `auth-service-tests.cs` |
| DB | Trùng username (kể cả khác hoa/thường) → `UsernameTaken` / HTTP 409 | `auth-service-tests.cs`, `auth-api-tests.cs` |
| DB | 10 request đăng ký **đồng thời** cùng username → đúng 1 thành công | `auth-service-tests.cs` |
| DB | Đăng nhập đúng → token + cập nhật `LastLoginAt` | `auth-service-tests.cs` |
| DB | Sai mật khẩu / user không tồn tại → không có token (HTTP 401) | `auth-service-tests.cs`, `auth-api-tests.cs` |
| DB | Đăng ký → đăng nhập → dùng token gọi route có bảo vệ | `auth-api-tests.cs` |

Kiểm thử liên thông trong `tests/server.tests/GoogleSignInFlowTests.cs` dùng Kestrel, PostgreSQL tạm và Google giả. Một người chơi Google cùng hai người chơi dùng mật khẩu hoàn tất ba vòng. Sau khi đăng nhập lại, người chơi Google xem được điểm đã lưu.

## Giao thức

| Endpoint | Body | Thành công | Lỗi |
| :--- | :--- | :--- | :--- |
| POST /api/auth/register | `{ "username", "password", "email"? }` | 200 `AuthResult` | 400 input sai, 409 trùng username |
| POST /api/auth/login | `{ "username", "password" }` | 200 `AuthResult` | 400 thiếu body, 401 sai tài khoản hoặc mật khẩu |
| GET /api/auth/google/config | — | 200 `{ "clientId": "…" }` hoặc `null` ở trường `clientId` | 429 khi vượt hạn mức |
| POST /api/auth/google/login | `{ "code", "codeVerifier", "redirectUri", "nonce" }` | 200 `AuthResult` | 400 từ chối, 502 lỗi kết nối Google |

`AuthResult` = `{ "userId", "username", "accessToken", "expiresAt", "email"? }`. Token: JWT HS256, thời hạn `Jwt:ExpiresMinutes` (mặc định 60 phút), claim `sub` = UserId, `unique_name` = Username.
Gửi token qua header `Authorization: Bearer <token>`. SignalR client dùng `AccessTokenProvider`, token đi qua `?access_token=`.

## Quy ước khi thêm test

- Đặt tên theo dạng `HanhDong_DieuKien_KetQua`, viết theo Arrange–Act–Assert.
- Test cần database phải có `[Trait("Category", "Integration")]` và dùng `PostgresFixture`, không trỏ vào DB dùng chung.
- Mỗi test tự tạo dữ liệu riêng (DB riêng); không phụ thuộc thứ tự chạy.
- Không để test rỗng hoặc không có `Assert`.
