<div align="center">
  <img src="https://img.shields.io/badge/Status-Production_Ready-success?style=for-the-badge" alt="Status">
  <img src="https://img.shields.io/badge/Version-1.0.0-blue?style=for-the-badge" alt="Version">
  <img src="https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet" alt=".NET">
  <img src="https://img.shields.io/badge/Next.js-15-black?style=for-the-badge&logo=next.js" alt="Next.js">
  
  <h1>🏢 PHƯƠNG NAM CRM</h1>
  <p><b>Hệ thống Quản trị Quan hệ Khách hàng & Quản lý Dự án Bất động sản Toàn diện</b></p>
</div>

---

## 🌟 Giới thiệu Dự án

**Phương Nam CRM** là một nền tảng quản trị doanh nghiệp chuyên biệt dành cho lĩnh vực Bất động sản. Hệ thống cung cấp giải pháp toàn diện từ khâu quản lý giỏ hàng, quỹ căn, theo dõi lead (khách hàng tiềm năng), đến quản lý giao dịch, tự động hóa tính toán hoa hồng phức tạp và báo cáo thống kê theo thời gian thực.

Dự án được xây dựng trên nền tảng **Clean Architecture**, hướng tới sự ổn định, bảo mật cao và dễ dàng mở rộng, sẵn sàng đáp ứng nhu cầu hoạt động thực tế của doanh nghiệp (Enterprise-ready).

## 🚀 Các Tính Năng Nổi Bật

### 💼 Quản lý Bán hàng & Giao dịch
- **Quản lý Giỏ hàng BĐS đa dạng:** Hỗ trợ cả Đất nền (Phân khu, Lô) và Chung cư (Tòa, Tầng, Số phòng).
- **Quy trình Phê duyệt:** Workflow phê duyệt giao dịch nhiều bước dành cho Quản lý/Giám đốc.
- **Tính toán Hoa hồng Tự động:** Xử lý luật hoa hồng phức tạp, tỷ lệ lũy tiến, chia hoa hồng theo nhóm/nhiều Sales.
- **Sinh Hợp đồng Tự động:** Tự động tạo và xuất file Hợp đồng Mua bán/Đặt cọc (PDF) bằng QuestPDF.

### 👥 Quản lý Khách hàng & CRM
- **Bảo mật Thông tin Khách hàng:** Mã hóa dữ liệu nhạy cảm (CCCD/CMND) bằng thuật toán **AES-256-GCM**.
- **Quản lý Leads theo Kanban:** Trực quan hóa hành trình khách hàng qua 6 giai đoạn bán hàng.
- **Quản lý Chiến dịch Marketing:** Theo dõi hiệu quả đa kênh, thống kê tỷ lệ chuyển đổi.
- **Công việc & Nhắc nhở (Tasks):** Lập lịch hẹn, theo dõi công việc chăm sóc khách hàng.

### ⚡ Tính Năng Cốt Lõi
- **Thông báo Real-time (SignalR):** Cập nhật ngay lập tức các thay đổi trạng thái giao dịch, duyệt đơn.
- **Quản lý File/Uploads:** Hỗ trợ kéo-thả tải lên hợp đồng, chứng từ giao dịch.
- **Tìm kiếm Toàn cục (Global Search):** Tra cứu siêu tốc mọi thông tin từ Khách hàng, BĐS đến Giao dịch trên toàn hệ thống.
- **Dashboard & Báo cáo:** Các biểu đồ trực quan, hỗ trợ xuất báo cáo Excel/PDF định kỳ.

## 💻 Công Nghệ Sử Dụng (Tech Stack)

### Backend
- **Framework:** ASP.NET Core 9 (C#)
- **Kiến trúc:** Clean Architecture, Repository Pattern
- **Database:** SQL Server 2022 (Entity Framework Core 9 - Code First)
- **Bảo mật:** JWT Auth, BCrypt.Net (Password), AES-256-GCM (Data Encryption)
- **Real-time:** SignalR
- **Logging:** Serilog (Rolling file)

### Frontend
- **Framework:** Next.js 15 (App Router, TypeScript)
- **Styling:** Tailwind CSS
- **State Management & Fetching:** Axios, React Context API
- **UI Components:** React Hot Toast, Custom UI Components

### DevOps & Triển khai
- **Containerization:** Docker & Docker Compose (Multi-stage builds)
- **Web Server / Reverse Proxy:** Nginx (Cấu hình HTTPS/SSL, Rate Limiting)
- **CI/CD & Automation:** Scripts tự động sao lưu Database hàng ngày

## 📂 Cấu Trúc Mã Nguồn

```text
D:\PHUONG_NAM\
├── src/
│   ├── PhuongNamCRM.API/          # Entry point, Controllers, SignalR Hubs
│   ├── PhuongNamCRM.Application/  # DTOs, Interfaces, Service Contracts
│   ├── PhuongNamCRM.Domain/       # Entities, Enums, Business Rules
│   └── PhuongNamCRM.Infrastructure/ # EF Core DbContext, Repositories, Security
├── frontend/                      # Mã nguồn Next.js 15 (App Router)
├── tests/                         # Unit tests (xUnit, Moq, FluentAssertions)
├── docker-compose.yml             # Môi trường Development
└── docker-compose.prod.yml        # Môi trường Production (Kèm Nginx & SSL)
```

## 🛠️ Hướng Dẫn Cài Đặt (Local Development)

### 1. Yêu cầu hệ thống
- .NET 9 SDK
- Node.js 20+
- SQL Server (LocalDB hoặc SQLEXPRESS)

### 2. Thiết lập Backend
```bash
# 1. Đi tới thư mục gốc
cd D:\PHUONG_NAM

# 2. Tạo database và chạy Migrations
dotnet ef database update --project src/PhuongNamCRM.Infrastructure --startup-project src/PhuongNamCRM.API

# 3. Chạy API (Mặc định: http://localhost:8080)
dotnet run --project src/PhuongNamCRM.API
```

### 3. Thiết lập Frontend
```bash
# 1. Đi tới thư mục frontend
cd frontend

# 2. Cài đặt dependencies
npm install

# 3. Chạy dev server (Mặc định: http://localhost:3000)
npm run dev
```

### 4. Tài khoản Demo
Sau khi hệ thống khởi chạy, bạn có thể gọi API `POST /api/v1/dev/seed` để khởi tạo dữ liệu mẫu (Ecocity Premia).
Tất cả mật khẩu mặc định là: `Admin@2025`
- Giám đốc: `giamdoc@phuongnam.vn`
- Quản lý: `quanly@phuongnam.vn`
- Nhân viên Sales: `sales@phuongnam.vn`

## 🐳 Hướng Dẫn Triển Khai (Production Docker)

Dự án đã được cấu hình sẵn để chạy trên Docker ở môi trường thực tế, bao gồm cả Nginx và SSL.

```bash
# 1. Cấu hình biến môi trường
cp .env.example .env
# (Sửa các giá trị trong .env cho phù hợp)

# 2. Build và khởi chạy các containers
docker-compose -f docker-compose.prod.yml up -d --build
```
> **Lưu ý:** Xem chi tiết hướng dẫn cấu hình SSL Let's Encrypt tại `nginx/README.md`.

## 📚 Tài Liệu Tham Khảo

- [Tóm tắt Dự án (Chi tiết)](PROJECT_SUMMARY.md)
- [Thiết kế Cơ sở dữ liệu](01_database_schema.md)
- [Tài liệu API](02_api_document.md)
- [Cấu trúc Thư mục Hệ thống](03_folder_structure.md)

---
*© 2026 Phuong Nam Real Estate. Built with ❤️ and cutting-edge technologies.*
