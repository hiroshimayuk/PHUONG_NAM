# 📋 TÓM TẮT DỰ ÁN — PHƯƠNG NAM CRM
> Dùng để bàn giao cho AI ở conversation mới. Đọc file này là đủ context.

---

## 1. TỔNG QUAN DỰ ÁN

**Tên:** Hệ thống CRM + Quản lý Dự án — Công ty TNHH BĐS và Xây dựng Phương Nam  
**Workspace:** `D:\PHUONG_NAM\`  
**Dữ liệu mẫu thực tế:** `D:\PHUONG_NAM\thuctapweb\` (PDF/Excel giỏ hàng Ecocity Premia)

### Tech Stack đã chọn
| Thành phần | Công nghệ |
|---|---|
| Backend | C# .NET 9, RESTful API |
| Database | SQL Server (EF Core 9) |
| Frontend | Next.js 16 (TypeScript, App Router) |
| Auth | JWT (HMAC-SHA256) + BCrypt |
| Deploy | Docker + docker-compose |

---

## 2. CẤU TRÚC THƯ MỤC

```
D:\PHUONG_NAM\
├── PhuongNamCRM.sln
├── docker-compose.yml                  ✅ Hoàn thành
├── thuctapweb/                         📂 Dữ liệu mẫu gốc (PDF/Excel)
│
├── src/
│   ├── PhuongNamCRM.API/               ✅ Entry point, Controllers, Program.cs
│   │   ├── Controllers/
│   │   │   ├── AuthController.cs
│   │   │   ├── PropertiesController.cs
│   │   │   ├── CustomersController.cs
│   │   │   └── ApiResponse.cs          (wrapper chuẩn)
│   │   ├── Dockerfile
│   │   ├── Program.cs
│   │   └── appsettings.json
│   │
│   ├── PhuongNamCRM.Application/       ✅ DTOs, Interfaces
│   │   ├── DTOs/AppDtos.cs             (tất cả DTO)
│   │   └── Interfaces/
│   │       ├── IRepositories.cs
│   │       └── IAuthService.cs
│   │
│   ├── PhuongNamCRM.Domain/            ✅ Entities, Enums
│   │   ├── Entities/
│   │   │   ├── User.cs + Role.cs
│   │   │   ├── Property.cs             (+ PropertyType, ConstructionStatus, StatusHistory)
│   │   │   ├── Project.cs + Subdivision.cs
│   │   │   ├── Customer.cs             (+ LeadSource, CustomerActivity)
│   │   │   └── Transaction.cs          (+ PaymentSchedule, DiscountPolicy, Commission)
│   │   └── Enums/SaleStatus.cs         (SaleStatus, LeadStatus, TransactionStatus, ActivityType)
│   │
│   └── PhuongNamCRM.Infrastructure/    ✅ EF Core, Repos, Security
│       ├── Persistence/
│       │   ├── AppDbContext.cs          (với seed data: Roles, PropertyTypes, LeadSources...)
│       │   └── Configurations/EntityConfigurations.cs
│       ├── Repositories/
│       │   ├── PropertyRepository.cs
│       │   └── UserRepository.cs       (+ CustomerRepository)
│       ├── Security/
│       │   ├── JwtTokenService.cs
│       │   ├── BcryptPasswordHasher.cs
│       │   └── AuthService.cs
│       └── DependencyInjection.cs
│
└── frontend/                           ✅ Next.js 16, đang chạy port 3000
    └── src/app/
        ├── globals.css                 (Design system đầy đủ, dark mode)
        ├── layout.tsx                  (AuthProvider root)
        ├── page.tsx                    (redirect → /dashboard)
        ├── login/page.tsx              ✅ Login 2-cột, demo accounts, AuthContext
        ├── contexts/AuthContext.tsx    ✅ JWT session, login/logout
        ├── lib/api.ts                  ✅ Axios client + tất cả API modules
        └── (app)/
            ├── layout.tsx              (Protected route, loading spinner)
            ├── dashboard/page.tsx      ✅ Real data — stats + phân khu breakdown
            ├── gio-hang/page.tsx       ✅ Grid+Table, filter, detail modal
            ├── khach-hang/page.tsx     ✅ Paged list + create modal
            ├── giao-dich/page.tsx      ✅ Create TX + approval workflow
            ├── hoa-hong/page.tsx       ✅ Commission list
            ├── du-an/page.tsx          ✅ Project cards + subdivision detail
            ├── leads/page.tsx          ✅ Kanban board 6 stages + List view
            ├── chien-dich/page.tsx     ✅ Campaign list + lead source chart
            ├── phe-duyet/page.tsx      ✅ 2-tab approve/reject workflow
            └── bao-cao/page.tsx        ✅ KPIs + Donut + Bar chart (SVG)
```

---

## 3. TRẠNG THÁI HOÀN THÀNH

### ✅ Backend — Build thành công (dotnet build)
- **Domain entities:** User, Role, Project, Subdivision, Property, PropertyType, ConstructionStatus, PropertyStatusHistory, Customer, LeadSource, CustomerActivity, Transaction, PaymentSchedule, DiscountPolicy, Commission
- **Enums:** SaleStatus (Available/Reserved/Deposited/Sold/Locked), LeadStatus, TransactionStatus, ActivityType, CustomerPriority
- **EF Core:** DbContext + Fluent API configs + Seed data cơ bản
- **Repositories:** PropertyRepository (paged query + status update + statistics), UserRepository, CustomerRepository
- **Security:** JWT HMAC-SHA256, BCrypt password hashing
- **Controllers:** Auth (login/refresh/logout/me), Properties (list/detail/updateStatus/statistics), Customers (list/create/logActivity)
- **API response format chuẩn:** `{ success, message, data, timestamp }`
- **Docker:** Dockerfile + docker-compose với SQL Server 2022

### ✅ Frontend — Đang chạy tại http://localhost:3000
- **Design system (globals.css):** CSS variables dark mode, component classes (cards, badges, tables, buttons, modals, forms)
- **Sidebar:** Navigation đầy đủ 5 nhóm (Tổng quan, Bán hàng, Marketing, Quản lý, Hệ thống)
- **Dashboard:** Stat cards, Sales Pipeline bar chart, Giỏ hàng donut summary, Recent transactions table
- **Giỏ hàng:** KPI strip, filter bar (search + phân khu + loại + trạng thái), Grid view (property cards), Table view, Detail modal
- **Khách hàng:** Stat cards, filter bar, danh sách table với priority/status badges

### ⏳ Còn lại (nice-to-have)
- [x] ~~EF Core Migration + DB tạo thành công~~ ✅
- [x] ~~Seed 3 users (GiamDoc/QuanLy/Sales) password Admin@2025~~ ✅
- [x] ~~Login page + AuthContext + Protected routes~~ ✅
- [x] ~~Kết nối Dashboard & Khách hàng với API thật~~ ✅
- [x] ~~TransactionRepository + TransactionsController~~ ✅
- [x] ~~ProjectsController + CommissionsController~~ ✅
- [x] ~~Trang /giao-dich, /hoa-hong, /du-an~~ ✅
- [x] ~~Trang /leads (Kanban), /chien-dich, /phe-duyet, /bao-cao~~ ✅
- [x] ~~Seed 50 lô Ecocity Premia (5 phân khu, giá thực tế)~~ ✅
- [ ] Campaign API (backend) — hiện chỉ mock data frontend
- [ ] RSA encryption CCCD nhạy cảm
- [ ] Docker production build + nginx
- [ ] Unit tests (xUnit backend, Jest frontend)
- [ ] Cài đặt tài khoản (đổi mật khẩu, profile)

### 🔑 SQL Server: MSI\SQLEXPRESS (Windows Auth)

---

## 4. KEY BUSINESS LOGIC — GIỎ HÀNG

### Dữ liệu thực tế từ Ecocity Premia (tham khảo file mẫu):
- **Phân khu:** London (LDN), Paris (PAR), Geneva (GNV), Milano (MI), Madrid (MA)
- **Loại BĐS:** Biệt Thự (BT), Nhà Phố (NP), Căn Hộ (CH), Lô Đất (LO)
- **Mã kỹ thuật:** `GV3.1.2`, `LK5.2.5`, `NP1.2.24`...
- **Mã thương mại:** `L12`, `ML44`, `MD64`...
- **Giá Rumor:** Giá dự kiến Min/Max trước khi mở bán chính thức
- **Trạng thái thi công:** Chưa thi công / Đang thi công / Đã cất nóc / Hoàn thiện / Đã nghiệm thu

### State Machine — SaleStatus (quan trọng):
```
Available → Reserved → Deposited → Sold
Available → Locked
Reserved  → Available  (hủy đặt)
Locked    → Available
```
> Logic này đã implement trong `PropertiesController.UpdateStatus()`

### Luồng thanh toán mẫu:
- Cọc 100 triệu
- Đợt 1: 30% (~2.5 tỷ)
- Ngân hàng giải ngân: 70% (~5.9 tỷ)

---

## 5. CẤU HÌNH & CREDENTIALS (DEV)

```
SQL Server:
  Server: localhost,1433
  Database: PhuongNamCRM
  User: sa / Password: PhuongNam@2025

JWT:
  Secret: PhuongNam-Super-Secret-Key-2025-Min32Chars!!
  Issuer: phuongnam.vn
  ExpiryMinutes: 60

Frontend: http://localhost:3000  (npm run dev trong D:\PHUONG_NAM\frontend)
Backend:  http://localhost:8080  (hoặc dotnet run trong src/PhuongNamCRM.API)
Swagger:  http://localhost:8080/swagger
```

---

## 6. CÁC LỆNH QUAN TRỌNG

```powershell
# Chạy backend
cd D:\PHUONG_NAM
dotnet run --project src/PhuongNamCRM.API

# Chạy frontend
cd D:\PHUONG_NAM\frontend
npm run dev

# Build kiểm tra
cd D:\PHUONG_NAM
dotnet build PhuongNamCRM.sln

# Docker (cần có Docker Desktop)
cd D:\PHUONG_NAM
docker-compose up -d

# EF Migration (chưa chạy — việc tiếp theo)
cd D:\PHUONG_NAM
dotnet ef migrations add InitialCreate --project src/PhuongNamCRM.Infrastructure --startup-project src/PhuongNamCRM.API
dotnet ef database update --project src/PhuongNamCRM.Infrastructure --startup-project src/PhuongNamCRM.API
```

---

## 7. API ENDPOINTS ĐÃ IMPLEMENT

| Method | Endpoint | Auth | Mô tả |
|---|---|---|---|
| POST | `/api/v1/auth/login` | ❌ | Đăng nhập, trả JWT |
| POST | `/api/v1/auth/refresh-token` | ❌ | Làm mới token |
| POST | `/api/v1/auth/logout` | ✅ | Đăng xuất |
| GET | `/api/v1/auth/me` | ✅ | Thông tin user hiện tại |
| GET | `/api/v1/properties` | ✅ | Danh sách lô (filter + phân trang) |
| GET | `/api/v1/properties/{id}` | ✅ | Chi tiết lô + lịch sử trạng thái |
| PATCH | `/api/v1/properties/{id}/status` | QuanLy/GiamDoc | Cập nhật trạng thái |
| GET | `/api/v1/properties/statistics` | ✅ | Thống kê theo phân khu |
| GET | `/api/v1/customers` | ✅ | Danh sách khách hàng |
| POST | `/api/v1/customers` | ✅ | Tạo khách hàng mới |
| POST | `/api/v1/customers/{id}/activities` | ✅ | Ghi nhật ký chăm sóc |
| GET | `/api/v1/transactions` | ✅ | Danh sách giao dịch (filter + paged) |
| GET | `/api/v1/transactions/{id}` | ✅ | Chi tiết giao dịch |
| POST | `/api/v1/transactions` | ✅ | Tạo giao dịch mới + lịch thanh toán |
| PATCH | `/api/v1/transactions/{id}/status` | QuanLy/GiamDoc | Duyệt/Từ chối/Hoàn tất |
| GET | `/api/v1/projects` | ✅ | Danh sách dự án + phân khu |
| GET | `/api/v1/projects/{id}` | ✅ | Chi tiết dự án |
| POST | `/api/v1/projects` | QuanLy/GiamDoc | Tạo dự án mới |
| POST | `/api/v1/projects/{id}/subdivisions` | QuanLy/GiamDoc | Thêm phân khu |
| GET | `/api/v1/commissions` | ✅ | Danh sách hoa hồng |
| POST | `/api/v1/dev/seed` | ❌ Dev only | Seed dữ liệu mẫu Ecocity Premia |

---

## 8. NuGet PACKAGES

| Project | Package |
|---|---|
| Infrastructure | EF Core SqlServer 9.0.4, EF Core Design, BCrypt.Net-Next 4.0.3, Extensions.Configuration, Extensions.DependencyInjection |
| API | JwtBearer 9.0.4, Swashbuckle 7.3.1 |
| Application | FluentValidation.AspNetCore 11.3.0 |
