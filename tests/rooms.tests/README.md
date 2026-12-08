# Rooms Module Unit Tests (`tests/rooms.tests`)

Bộ kiểm thử tự động cho module quản lý phòng (`src/modules/rooms/`) và tầng giao tiếp `GameHub`.

## Danh sách kịch bản kiểm thử

1. **Tạo và vào phòng hợp lệ (`CreateAndValidJoin_ReturnsConsistentSnapshot`):** Kiểm tra tạo phòng mới, gắn quyền chủ phòng (Host) và trả về `RoomSnapshot` bất biến.
2. **Phòng không tồn tại hoặc đã đầy (`JoinRoom_MissingOrFullRoom_ThrowsException`):** Từ chối khi `RoomId` sai hoặc số người chơi đạt mức `MaxPlayers`.
3. **Vào trùng phòng & Kết nối lại (`DuplicateJoinOrReconnect_UpdatesConnectionWithoutDuplicatingPlayer`):** Không tạo bản sao người chơi và cập nhật đúng `ConnectionId` mới.
4. **Phân quyền chủ phòng (`SetPlayingState_ByNonHost_ThrowsUnauthorized`):** Chặn thành viên thường thực hiện thao tác chỉ dành cho Host.
5. **Chủ phòng rời phòng & Dọn dẹp phòng trống (`HostDeparture_TransfersHostToNextPlayer_AndCleansUpWhenEmpty`):** Tự động chuyển quyền Host cho người vào tiếp theo và xóa phòng khỏi RAM khi không còn thành viên.
6. **Nhiều người vào phòng đồng thời (`SimultaneousJoins_OnOneRemainingSlot_AllowsOnlyOnePlayer`):** Kiểm tra tính an toàn đa luồng (thread-safety) khi 10 luồng cùng tranh 1 chỗ trống cuối cùng.

## Cách chạy kiểm thử

Chạy bằng .NET CLI từ thư mục gốc của repository:

```bash
dotnet test tests/rooms.tests/rooms.tests.csproj