# Kiểm thử UI – Trò chơi Draw & Guess

> Tài liệu hướng dẫn chạy thử (manual smoke/UI test) các chức năng giao diện của game vẽ và đoán.
> Đánh dấu kết quả: ✅ Pass · ❌ Fail · ⚠️ Có lỗi nhỏ · ⏭️ Bỏ qua

## 0. Thông tin phiên kiểm thử

| Mục | Giá trị |
|---|---|
| Người test | |
| Ngày test | |
| Phiên bản / build | |
| Trình duyệt / thiết bị | |
| Hệ điều hành | |
| Độ phân giải màn hình | |
| Môi trường (dev / staging / prod) | |

### Chuẩn bị
- [ ] Mở ít nhất **2–3 cửa sổ/thiết bị** (1 host, 1 người vẽ, 1 người đoán) để test đa người chơi.
- [ ] Dùng 1 cửa sổ ẩn danh để giả lập người chơi mới.
- [ ] Mở DevTools (Console + Network) để theo dõi lỗi.
- [ ] Chuẩn bị bút cảm ứng/chuột/ngón tay để test cách vẽ khác nhau.

---

## 1. Màn hình chính & vào game

| ID | Bước thực hiện | Kết quả mong đợi | Kết quả |
|---|---|---|---|
| UI-001 | Mở trang game | Trang tải xong, hiển thị logo, tên game, nút chính; không lỗi Console | |
| UI-002 | Để trống tên rồi bấm "Chơi" | Hiện thông báo yêu cầu nhập tên, không vào game | |
| UI-003 | Nhập tên quá dài / ký tự đặc biệt / emoji | Giới hạn độ dài hợp lý, không vỡ layout, không lỗi | |
| UI-004 | Chọn avatar / màu (nếu có) | Avatar được cập nhật và hiển thị đúng ở lobby | |
| UI-005 | Bấm "Tạo phòng" | Vào lobby với mã phòng, người tạo là host | |
| UI-006 | Nhập mã phòng đúng rồi "Tham gia" | Vào đúng phòng, tên xuất hiện ở danh sách người chơi | |
| UI-007 | Nhập mã phòng sai / phòng đầy / phòng đã bắt đầu | Thông báo lỗi rõ ràng, không treo UI | |

## 2. Lobby (phòng chờ)

| ID | Bước thực hiện | Kết quả mong đợi | Kết quả |
|---|---|---|---|
| UI-010 | Quan sát danh sách người chơi | Hiển thị tên, avatar, nhãn host | |
| UI-011 | Có người mới vào/rời phòng | Danh sách cập nhật realtime, không cần reload | |
| UI-012 | Bấm nút copy mã/link phòng | Sao chép thành công, có phản hồi (toast) | |
| UI-013 | Host đổi cài đặt (số vòng, thời gian vẽ, ngôn ngữ/chủ đề từ, số người tối đa) | Giá trị lưu đúng, người khác thấy cập nhật | |
| UI-014 | Người không phải host mở cài đặt | Cài đặt bị khóa/ẩn | |
| UI-015 | Host bấm "Bắt đầu" khi chỉ có 1 người | Bị chặn hoặc cảnh báo cần tối thiểu số người | |
| UI-016 | Host bấm "Bắt đầu" khi đủ người | Tất cả người chơi chuyển sang màn hình game cùng lúc | |
| UI-017 | Host rời phòng | Quyền host chuyển cho người khác (hoặc phòng đóng) và hiển thị đúng | |
| UI-018 | Kick người chơi (nếu có) | Người bị kick được đưa ra ngoài kèm thông báo | |

## 3. Bắt đầu lượt & chọn từ

| ID | Bước thực hiện | Kết quả mong đợi | Kết quả |
|---|---|---|---|
| UI-020 | Bắt đầu lượt mới | Hiển thị thông báo ai là người vẽ | |
| UI-021 | Người vẽ nhìn màn hình chọn từ | Có 2–3 từ gợi ý (hoặc 1 từ) để chọn | |
| UI-022 | Người đoán nhìn màn hình cùng lúc | Chỉ thấy "X đang chọn từ…", **không** thấy từ khóa | |
| UI-023 | Người vẽ chọn từ | Chuyển sang màn hình vẽ, đồng hồ bắt đầu chạy | |
| UI-024 | Người vẽ không chọn từ trong thời gian quy định | Hệ thống tự chọn từ hoặc bỏ lượt, không treo | |
| UI-025 | Người đoán xem gợi ý từ | Hiển thị dấu gạch dưới đúng số ký tự (vd: `_ _ _ _ _`) | |

## 4. Canvas & công cụ vẽ (người vẽ)

| ID | Bước thực hiện | Kết quả mong đợi | Kết quả |
|---|---|---|---|
| UI-030 | Vẽ nét tự do bằng chuột | Nét vẽ mượt, đúng vị trí con trỏ | |
| UI-031 | Vẽ bằng cảm ứng (điện thoại/tablet) | Vẽ được, trang không bị cuộn/zoom khi vẽ | |
| UI-032 | Đổi màu bút | Màu mới áp dụng cho nét tiếp theo, nét cũ giữ nguyên | |
| UI-033 | Đổi độ dày nét (nhỏ → lớn) | Độ dày thay đổi đúng, có preview kích thước | |
| UI-034 | Chọn công cụ tẩy | Xóa được nét vẽ, con trỏ đổi phù hợp | |
| UI-035 | Dùng công cụ tô màu/fill (nếu có) | Tô đúng vùng kín, không tràn | |
| UI-036 | Dùng Undo (Ctrl+Z / nút) | Hoàn tác nét gần nhất, đồng bộ cho người xem | |
| UI-037 | Dùng Redo (nếu có) | Làm lại nét đã hoàn tác | |
| UI-038 | Bấm "Xóa tất cả" | Canvas trống (có xác nhận nếu thiết kế yêu cầu), đồng bộ cho người xem | |
| UI-039 | Vẽ ra mép/ngoài vùng canvas rồi thả chuột ngoài | Nét kết thúc đúng, không bị "dính" chuột | |
| UI-040 | Vẽ nhanh liên tục / nhiều nét | Không giật lag, không mất nét | |
| UI-041 | Vẽ khi hết giờ | Công cụ vẽ bị khóa sau khi hết giờ | |
| UI-042 | Người đoán thử tương tác với canvas | Canvas ở chế độ chỉ xem, không vẽ được | |

## 5. Đồng bộ canvas realtime (người đoán)

| ID | Bước thực hiện | Kết quả mong đợi | Kết quả |
|---|---|---|---|
| UI-050 | Người vẽ vẽ nét mới | Người đoán thấy nét xuất hiện gần như tức thì | |
| UI-051 | Người vẽ đổi màu/độ dày | Hiển thị đúng ở máy người đoán | |
| UI-052 | Người vẽ undo/xóa tất cả | Canvas người đoán cập nhật tương ứng | |
| UI-053 | Người mới vào giữa lượt | Thấy được toàn bộ hình đã vẽ đến thời điểm hiện tại | |
| UI-054 | So sánh tỷ lệ canvas giữa các thiết bị khác kích thước | Hình không bị méo/lệch tỷ lệ | |

## 6. Đoán từ & chat

| ID | Bước thực hiện | Kết quả mong đợi | Kết quả |
|---|---|---|---|
| UI-060 | Người đoán nhập đáp án sai | Hiện trong khung chat như tin nhắn thường | |
| UI-061 | Người đoán nhập đáp án đúng | Hiển thị "đã đoán đúng" (không lộ đáp án với người khác), cộng điểm | |
| UI-062 | Đáp án đúng nhưng khác hoa/thường, có dấu/khoảng trắng thừa | Xử lý nhất quán theo quy tắc đã định | |
| UI-063 | Người đoán gần đúng (nếu có tính năng "gần đúng") | Hiện thông báo "gần đúng", không lộ từ | |
| UI-064 | Người đã đoán đúng nhắn tin | Tin nhắn không lộ cho người chưa đoán (nếu thiết kế vậy) | |
| UI-065 | Người vẽ cố gõ từ khóa vào chat | Bị chặn hoặc ẩn | |
| UI-066 | Gửi tin nhắn rỗng / quá dài / spam liên tục | Bị chặn hoặc giới hạn, không vỡ layout | |
| UI-067 | Chat có nhiều tin nhắn | Tự cuộn xuống tin mới nhất, có thể cuộn xem lại | |
| UI-068 | Nhấn Enter để gửi | Gửi được, ô nhập được làm trống và giữ focus | |
| UI-069 | Gợi ý chữ cái (hint) theo thời gian | Một số chữ lộ dần đúng theo cấu hình | |

## 7. Đồng hồ & trạng thái lượt

| ID | Bước thực hiện | Kết quả mong đợi | Kết quả |
|---|---|---|---|
| UI-070 | Quan sát đồng hồ đếm ngược | Đếm đều, đồng bộ giữa các máy (sai lệch nhỏ) | |
| UI-071 | Hết giờ | Lượt kết thúc, hiển thị từ đúng cho mọi người | |
| UI-072 | Tất cả người đoán đúng trước khi hết giờ | Lượt kết thúc sớm | |
| UI-073 | Người vẽ thoát giữa lượt | Lượt được bỏ qua/chuyển người, không treo game | |
| UI-074 | Chuyển tab trình duyệt rồi quay lại | Đồng hồ và canvas vẫn đúng trạng thái | |

## 8. Bảng điểm & kết quả

| ID | Bước thực hiện | Kết quả mong đợi | Kết quả |
|---|---|---|---|
| UI-080 | Xem bảng điểm trong lượt | Cập nhật realtime, sắp xếp đúng theo điểm | |
| UI-081 | Cuối mỗi lượt | Hiện màn hình tóm tắt: từ đúng + điểm cộng của từng người | |
| UI-082 | Điểm người đoán nhanh vs chậm | Đoán nhanh được điểm cao hơn (theo luật game) | |
| UI-083 | Điểm của người vẽ | Được cộng khi có người đoán đúng | |
| UI-084 | Kết thúc toàn bộ game | Hiện bảng xếp hạng cuối, nổi bật người thắng/top 3 | |
| UI-085 | Bấm "Chơi lại" / "Về lobby" | Về lobby, điểm reset, giữ nguyên người chơi | |
| UI-086 | Bấm "Rời phòng" | Về màn hình chính, không còn trong phòng | |

## 9. Âm thanh & hiệu ứng (nếu có)

| ID | Bước thực hiện | Kết quả mong đợi | Kết quả |
|---|---|---|---|
| UI-090 | Âm thanh khi đoán đúng / hết giờ / sắp hết giờ | Phát đúng thời điểm, âm lượng hợp lý | |
| UI-091 | Bật/tắt âm thanh | Nút mute hoạt động và nhớ lựa chọn | |
| UI-092 | Hiệu ứng chuyển màn hình / confetti | Mượt, không che nội dung quan trọng | |

## 10. Kết nối & xử lý lỗi

| ID | Bước thực hiện | Kết quả mong đợi | Kết quả |
|---|---|---|---|
| UI-100 | Tắt mạng 5–10 giây rồi bật lại | Hiện trạng thái "mất kết nối" và tự kết nối lại | |
| UI-101 | Reload trang giữa game | Quay lại được phòng hoặc có thông báo rõ ràng | |
| UI-102 | Mạng chậm (throttle "Slow 3G") | UI vẫn dùng được, có chỉ báo tải | |
| UI-103 | Server lỗi/ngắt kết nối | Thông báo lỗi thân thiện, có nút thử lại/về trang chủ | |
| UI-104 | Mở cùng phòng ở 2 tab bằng cùng một người chơi | Xử lý hợp lý (không nhân đôi người chơi) | |

## 11. Responsive & tương thích

| ID | Thiết bị / Kích thước | Kết quả mong đợi | Kết quả |
|---|---|---|---|
| UI-110 | Desktop ≥ 1280px | Bố cục đủ: canvas, chat, bảng điểm, công cụ | |
| UI-111 | Laptop nhỏ ~1024px | Không tràn/che nội dung | |
| UI-112 | Tablet ~768px (dọc/ngang) | Layout thích ứng, dùng cảm ứng vẽ tốt | |
| UI-113 | Điện thoại ~375px (dọc) | Canvas đủ lớn, công cụ/chat truy cập được | |
| UI-114 | Điện thoại xoay ngang | Layout không vỡ, vẽ được | |
| UI-115 | Bàn phím ảo hiện khi nhập chat | Không che ô nhập/canvas quan trọng | |
| UI-116 | Chrome / Firefox / Safari / Edge | Chức năng và giao diện nhất quán | |
| UI-117 | Zoom trình duyệt 80% – 150% | Giao diện vẫn dùng được | |

## 12. Hiệu năng & khả năng truy cập

| ID | Hạng mục | Kết quả mong đợi | Kết quả |
|---|---|---|---|
| UI-120 | Thời gian tải trang lần đầu | Chấp nhận được (< 3 giây trên mạng tốt) | |
| UI-121 | Vẽ liên tục 2–3 phút | Không giảm FPS rõ rệt, không rò rỉ bộ nhớ | |
| UI-122 | Chơi nhiều vòng liên tiếp (vd 8+ người) | Ổn định, không lag | |
| UI-123 | Điều hướng bằng bàn phím (Tab/Enter) | Các nút chính truy cập được, có viền focus | |
| UI-124 | Độ tương phản chữ/nền | Dễ đọc, đặc biệt đồng hồ và bảng điểm | |
| UI-125 | Nút công cụ trên cảm ứng | Đủ lớn (≥ 44px), dễ bấm | |
| UI-126 | Console trình duyệt | Không có lỗi đỏ (error) trong suốt phiên chơi | |

---

## 13. Kịch bản chạy thử tổng thể (End-to-end)

Thực hiện một ván hoàn chỉnh với 3 người chơi (A = host, B, C), 2 vòng, 60 giây/lượt:

1. A tạo phòng, đặt 2 vòng + 60 giây, copy mã phòng.
2. B và C vào phòng bằng mã; kiểm tra danh sách người chơi cập nhật.
3. A bắt đầu game; xác nhận cả 3 máy chuyển màn hình cùng lúc.
4. Lượt 1: A vẽ; B đoán sai 1 lần rồi đoán đúng; C không đoán. Kiểm tra điểm, gợi ý chữ, đồng hồ.
5. Lượt 2: B vẽ; dùng đủ công cụ (đổi màu, độ dày, tẩy, undo, xóa tất cả); A và C đoán.
6. Lượt 3: C vẽ; để hết giờ mà không ai đoán. Kiểm tra màn hình tóm tắt.
7. Giữa ván: B tắt mạng 10 giây rồi bật lại; kiểm tra tự kết nối lại.
8. Kết thúc: xem bảng xếp hạng, bấm "Chơi lại", rồi "Rời phòng".

**Kết quả tổng thể:** ☐ Pass ☐ Fail  
**Ghi chú:**

---

## 14. Mẫu báo cáo lỗi

```
ID test case:
Tiêu đề lỗi:
Mức độ:  ☐ Blocker  ☐ Critical  ☐ Major  ☐ Minor  ☐ Cosmetic
Môi trường (trình duyệt/thiết bị/build):
Các bước tái hiện:
  1.
  2.
  3.
Kết quả thực tế:
Kết quả mong đợi:
Tần suất xảy ra:  ☐ Luôn luôn  ☐ Thỉnh thoảng  ☐ Hiếm
Ảnh chụp / video / log Console:
```

## 15. Tổng kết

| Nhóm | Tổng case | Pass | Fail | Bỏ qua |
|---|---|---|---|---|
| 1. Màn hình chính | 7 | | | |
| 2. Lobby | 9 | | | |
| 3. Chọn từ | 6 | | | |
| 4. Canvas & công cụ | 13 | | | |
| 5. Đồng bộ realtime | 5 | | | |
| 6. Đoán từ & chat | 10 | | | |
| 7. Đồng hồ | 5 | | | |
| 8. Bảng điểm | 7 | | | |
| 9. Âm thanh & hiệu ứng | 3 | | | |
| 10. Kết nối & lỗi | 5 | | | |
| 11. Responsive | 8 | | | |
| 12. Hiệu năng & a11y | 7 | | | |

**Kết luận:** ☐ Đạt để phát hành ☐ Cần sửa lỗi trước khi phát hành
