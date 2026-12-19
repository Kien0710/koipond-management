# KoiPond Management

> Hệ thống quản lý dịch vụ thiết kế & thi công hồ cá Koi — **ASP.NET Core 8 MVC**, kiến trúc 3 tầng.
> Service management system for a koi-pond design & construction business.

[![build](https://github.com/Kien0710/koipond-management/actions/workflows/build.yml/badge.svg)](https://github.com/Kien0710/koipond-management/actions/workflows/build.yml) ![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4) ![EF Core](https://img.shields.io/badge/EF%20Core-8-512BD4) ![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927) ![Status](https://img.shields.io/badge/status-course%20project-lightgrey)

| Trang chủ | Yêu cầu thi công (Admin) | Phân quyền |
|---|---|---|
| ![Home](docs/home.png) | ![Requests](docs/requests.png) | ![Roles](docs/roles.png) |

## Tính năng

- **Phân quyền** bằng ASP.NET Identity: Admin, Manager, nhân viên, khách hàng — đăng nhập, quên/đổi mật khẩu, quản lý role.
- **Yêu cầu thi công / dịch vụ**: khách gửi yêu cầu kèm file đính kèm; quản lý theo dõi trạng thái và phản hồi.
- **Quản lý** khách hàng, nhân viên, sản phẩm, dự án, đánh giá – phản hồi.
- Trang giới thiệu dịch vụ (thiết kế cảnh quan, nhà vườn, hồ Koi).

## Kiến trúc

```
src/
├── KoiPond.Web            ASP.NET Core MVC — Controllers, Views, Identity, DI
├── KoiPond.Services       Business logic (I*Service → *Service)
└── KoiPond.Repositories   EF Core DbContext, Models, Repositories, Migrations
```

`Controller → Service → Repository → EF Core → SQL Server`, mọi lớp đăng ký qua Dependency Injection trong `Program.cs`.

## Chạy thử

Yêu cầu: .NET 8 SDK, SQL Server (LocalDB / Express).

```bash
# 1. Sửa chuỗi kết nối nếu cần: src/KoiPond.Web/appsettings.json → ConnectionStrings:MyConStr
# 2. Tạo database (migration InitialCreate)
dotnet tool install --global dotnet-ef
dotnet ef database update --project src/KoiPond.Repositories --startup-project src/KoiPond.Web
# 3. Chạy
dotnet run --project src/KoiPond.Web
```

Tạo tài khoản đầu tiên: trang **Đăng nhập → Sign Up**, chọn/nhập role `Admin` (role sẽ được tạo tự động).

## Thay đổi so với bản gốc của nhóm

- Gom về cấu trúc `src/`, tạo lại `KoiPond.sln`.
- **Gộp chuỗi migration** (vốn được tạo trên một database có sẵn nên không chạy lại được từ đầu) thành một migration `InitialCreate` sinh từ model hiện tại.
- **Sửa lỗi lộ dữ liệu:** file khách tải lên trước đây được đặt tên `họ-tên_số-điện-thoại_ngày` và phục vụ công khai từ `wwwroot/file`. Nay đặt tên ngẫu nhiên (GUID).
- **Chống CSRF toàn cục:** mọi request POST phải có anti-forgery token (`AutoValidateAntiforgeryTokenAttribute`); trước đây form đăng nhập, phân quyền và sửa người dùng không kiểm tra.
- **Kiểm tra file tải lên:** chỉ nhận ảnh / tài liệu (≤ 10 MB), chặn `.html`, `.svg`, `.js`… vì file được phục vụ công khai từ `wwwroot` (`Infrastructure/UploadRules.cs`).
- Chỉ Admin / Manager được tạo dự án mới.
- CI: GitHub Actions build solution mỗi lần push.
- Chuỗi kết nối mặc định dùng LocalDB; có thể ghi đè bằng biến môi trường `ConnectionStrings__MyConStr`.
- Bỏ file build, file IDE và các tệp tải lên trong quá trình demo.

## Nhóm & vai trò

Đồ án nhóm (11/2024). Repo gốc của nhóm: [Tiencodedao/DAT_THI_CONG_HO_CA_KOI](https://github.com/Tiencodedao/DAT_THI_CONG_HO_CA_KOI).

**Phần của tôi — [@Kien0710](https://github.com/Kien0710):** 17 commit trong repo nhóm; ghép và hoàn thiện phiên bản cuối của tầng web (Controllers, cấu hình DI, Identity) trước buổi báo cáo.

> Repo này là bản đã dọn dẹp để trưng bày: gom về cấu trúc `src/`, bỏ file build, file IDE và các tệp khách hàng tải lên trong quá trình demo.
