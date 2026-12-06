# auth.tests — Kiểm thử module Auth

Người phụ trách: **Nguyễn Hoàng Anh** (`feature/auth`).

Kiểm thử module `src/modules/auth`: kiểm tra dữ liệu đầu vào, băm mật khẩu, đăng ký, đăng nhập và phát JWT.
Các test HTTP API và xác thực SignalR hub nằm trong `tests/server.tests` (xem mục cuối).

## Cấu trúc

```text
tests/auth.tests/
├── unit/                           # Không cần Docker hay database
│   ├── auth-validator-tests.cs     # Luật username / mật khẩu / email
│   ├── jwt-token-service-tests.cs  # Token hợp lệ, hết hạn, bị sửa, sai key
│   └── auth-service-input-tests.cs # Input sai bị từ chối trước khi chạm DB
├── integration/                    # Cần Docker (Testcontainers PostgreSQL)
│   ├── postgres-fixture.cs         # 1 container cho cả collection, mỗi test 1 DB riêng
│   └── auth-service-tests.cs       # Đăng ký / đăng nhập với PostgreSQL thật
└── support/
    └── test-settings.cs            # Cấu hình JWT giả + dựng DI giống server
```

## Cách chạy

```bash
# Chỉ unit test (nhanh, không cần Docker)
dotnet test tests/auth.tests --filter "Category!=Integration"

# Toàn bộ, gồm integration test (Docker Desktop phải đang chạy)
dotnet test tests/auth.tests
```

Integration test tự bật container `postgres:17-alpine`, tạo một database tên ngẫu nhiên cho mỗi test, chạy migration rồi xóa container khi xong.
Chúng **không bao giờ** dùng database dev chung hay `.env`. Nếu Docker không chạy, các test này báo lỗi kết nối Docker; unit test vẫn chạy bình thường.

## Các trường hợp được kiểm thử

| Nhóm | Trường hợp | File |
| --- | --- | --- |
| Validator | Username 4–20 ký tự, chỉ chữ/số/`_`, không bắt đầu bằng số | `auth-validator-tests.cs` |
| Validator | Mật khẩu ≥ 6 ký tự, ≤ 128, có chữ in hoa + chữ số, không khoảng trắng | `auth-validator-tests.cs` |
| Validator | Email tùy chọn, ≤ 100 ký tự, đúng định dạng | `auth-validator-tests.cs` |
| JWT | Token hợp lệ, chứa `sub` (UserId) và `unique_name` (Username) | `jwt-token-service-tests.cs` |
| JWT | Token hết hạn / bị sửa payload / ký bằng key khác đều bị từ chối | `jwt-token-service-tests.cs` |
| Input | Đăng ký với input sai → `InvalidInput`, không truy cập DB | `auth-service-input-tests.cs` |
| Input | Đăng nhập thiếu hoặc quá dài → `null`, không truy cập DB | `auth-service-input-tests.cs` |
| DB | Đăng ký hợp lệ → có token, lưu đúng email | `auth-service-tests.cs` |
| DB | Mật khẩu không được lưu dạng thô | `auth-service-tests.cs` |
| DB | Trùng username (kể cả khác hoa/thường) → `UsernameTaken` | `auth-service-tests.cs` |
| DB | 10 request đăng ký **đồng thời** cùng username → đúng 1 thành công | `auth-service-tests.cs` |
| DB | Đăng nhập đúng → token + cập nhật `LastLoginAt` | `auth-service-tests.cs` |
| DB | Sai mật khẩu / user không tồn tại → `null` (không có token) | `auth-service-tests.cs` |

## Test liên quan trong `tests/server.tests`

| File | Nội dung | Cần Docker |
| --- | --- | --- |
| `hub-authorization-tests.cs` | Hub `/hubs/game`: không token / token hết hạn / sai key / bị sửa → 401; token hợp lệ → gọi `Ping` được | Không |
| `integration/auth-api-tests.cs` | `POST /api/auth/register` 200/400/409, `POST /api/auth/login` 200/401, luồng đăng ký → đăng nhập → kết nối hub | Có |
| `health-tests.cs` | `/health` trả 200 (dùng `ServerFactory` vì server cần cấu hình JWT khi khởi động) | Không |

```bash
dotnet test tests/server.tests --filter "Category!=Integration"
dotnet test tests/server.tests
```

## Quy ước khi thêm test

- Đặt tên theo dạng `HanhDong_DieuKien_KetQua`, viết theo Arrange–Act–Assert.
- Test cần database phải có `[Trait("Category", "Integration")]` và dùng fixture Testcontainers, không trỏ vào DB dùng chung.
- Mỗi test tự tạo dữ liệu riêng (DB riêng hoặc username ngẫu nhiên); không phụ thuộc thứ tự chạy.
- Không để test rỗng hoặc không có `Assert`.
