# Quy tắc vận hành Context cho AI (`GEMINI.md`)

Tài liệu này quy định cách AI quản lý và duy trì ngữ cảnh dự án qua Git để làm việc liên tục trên mọi máy.

## 1. Khi bắt đầu phiên làm việc mới
- Khi bắt đầu phiên làm việc mới hoặc khi người dùng nói **"tiếp tục"**, **LUÔN đọc `CONTEXT.md` trước tiên**.
- Chỉ đọc các file trong `docs/` hoặc `CHANGELOG.md` khi nhiệm vụ hiện tại liên quan trực tiếp đến phần đó; tránh đọc toàn bộ repo nếu không cần thiết.

## 2. Khi cập nhật Context ("lưu context" hoặc kết thúc tính năng/đề lớn)
Khi người dùng yêu cầu **"lưu context"** hoặc sau khi hoàn thành một tính năng/bài tập lớn, cập nhật `CONTEXT.md` theo các nguyên tắc sau:
1. **Giới hạn độ dài:** Giữ `CONTEXT.md` **dưới 150 dòng**.
2. **Dạng Snapshot:** Chỉ lưu **TRẠNG THÁI HIỆN TẠI & QUYẾT ĐỊNH**, không viết nhật ký dài dòng.
3. **Không dán code dài:** Tuyệt đối không dán đoạn code dài vào `CONTEXT.md`; chỉ ghi đường dẫn file/hàm/symbol liên quan.
4. **Xoay vòng lịch sử:** Đẩy các mục "Đã hoàn thành" cũ từ `CONTEXT.md` sang `CHANGELOG.md` để `CONTEXT.md` luôn gọn nhẹ (tối đa 5 gạch đầu dòng mới nhất).
5. **Tách tài liệu dài:** Nếu một chủ đề (DB schema, API spec, kiến trúc, hướng dẫn chi tiết) dài quá 30 dòng, tách ra file riêng trong `docs/` và chỉ để link tham chiếu trong `CONTEXT.md`.
