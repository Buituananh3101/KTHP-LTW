# CONTEXT — KTHP-LTW

## 1. Mục tiêu & Tech stack
- **Mục tiêu:** Kho lưu trữ ôn tập và giải các đề thi Kết thúc học phần Lập trình Web (KTHP-LTW).
- **Tech stack:** ASP.NET Core MVC (`.NET 11.0`, `net11.0`), Entity Framework Core `11.0.1` (Database First với `Microsoft.EntityFrameworkCore.SqlServer`), SQL Server (`script.sql`), HTML/CSS/JS/jQuery/Bootstrap.
- **Môi trường:** Windows, Visual Studio / `dotnet` CLI, SQL Server (SSMS).

## 2. Cấu trúc & File trọng tâm
- `KienThuc_LamBaiThi.md`: Cẩm nang tổng hợp quy trình làm bài thi chuẩn (Lab 1–6: EF Core, Layout/ViewComponent, Routing, CRUD/Validation, AJAX Filter/Pagination).
- `HuongDan_Code_SuaCode_De02_03_05_11.pdf`: Tài liệu hướng dẫn code & sửa code cho các đề 02, 03, 05, 11.
- `De KTHP/`: Project mẫu (`BuiTuanAnh_241230653`).
- Các thư mục đã có project ASP.NET Core (`.csproj`): `De02 - 20210702 v` (2 projects), `De03 - 20210703 v`, `De04 - 20210704 v`, `De05 - 20210705 v`, `De07 - 20261207`, `De10 - 20261210`, `De11 - 20261201`.
- Các thư mục mới có đề/template/SQL (chưa tạo `.csproj`): `De06 - 20261206`, `De08 - 20261208`, `De09 - 20261209`, `De12 - 20261202`, `De13 - 20261203`, `De14 - 20261204`, `De15 - 20261205`, `De16`.
- `.gitignore`: Đã cấu hình bỏ qua `.vs/`, `bin/`, `obj/`, `packages/`, file build/user của Visual Studio.

## 3. Quy ước bắt buộc
- **Lệnh build/chạy CLI (trong thư mục chứa `.csproj`):**
  - Build: `dotnet build`
  - Chạy: `dotnet run`
- **Database First (EF Core):** Chạy `script.sql` trong SSMS trước, sau đó scaffold model bằng `Scaffold-DbContext` (Package Manager Console) hoặc `dotnet ef dbcontext scaffold`.
- **Những điều cần tránh:**
  - Không commit thư mục `bin/`, `obj/`, `.vs/` lên Git.
  - Chuỗi kết nối SQL Server trong `appsettings.json` có thể khác nhau theo từng máy (tên server/tài khoản `sa`), cần kiểm tra lại khi pull về máy mới.

## 4. Đã hoàn thành gần đây
- Khởi tạo hệ thống quản lý Context trên Git (`GEMINI.md`, `CONTEXT.md`, `CHANGELOG.md`).
- Đã có sẵn các project ASP.NET Core cho `De KTHP`, `De02`, `De03`, `De04`, `De05`, `De07`, `De10`, `De11`.
- Đã tổng hợp tài liệu ôn tập trọng tâm tại `KienThuc_LamBaiThi.md`.

## 5. Đang làm dở / Lỗi cần xử lý
- Chưa có ghi nhận lỗi build/runtime đang mở (các đề `De06`, `De08`, `De09`, `De12`–`De16` hiện mới chỉ có tài nguyên đề/SQL/template, chưa khởi tạo project `.NET`).

## 6. Bước tiếp theo (Next steps)
1. Commit `GEMINI.md`, `CONTEXT.md`, `CHANGELOG.md` lên GitHub để đồng bộ giữa các máy.
2. Chọn đề tiếp theo cần luyện tập (ví dụ: `De06`, `De08`, `De09` hoặc `De12`–`De16`) để khởi tạo project ASP.NET Core MVC và triển khai.

## 7. Tài liệu tham chiếu (`docs/`)
- Hiện chưa có thư mục `docs/`; tài liệu hướng dẫn hiện đặt ở thư mục gốc (`KienThuc_LamBaiThi.md`, `HuongDan_Code_SuaCode_De02_03_05_11.pdf`).
