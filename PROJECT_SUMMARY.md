# 📋 TÓM TẮT DỰ ÁN — PHƯƠNG NAM CRM
> Dùng để bàn giao cho AI ở conversation mới. Đọc file này là đủ context.
> **Cập nhật lần cuối: 29/05/2026 — Tất cả nice-to-have tasks ✅ HOÀN THÀNH**

---

## 1. TỔNG QUAN DỰ ÁN

**Tên:** Hệ thống CRM + Quản lý Dự án — Công ty TNHH BĐS và Xây dựng Phương Nam  
**Workspace:** `D:\PHUONG_NAM\`  
**Dữ liệu mẫu thực tế:** `D:\PHUONG_NAM\thuctapweb\` (PDF/Excel giỏ hàng Ecocity Premia)

### Tech Stack
| Thành phần | Công nghệ |
|---|---|
| Backend | C# .NET 9, RESTful API, Clean Architecture (Repository Pattern) |
| Database | SQL Server MSI\SQLEXPRESS (EF Core 9 — code-first migrations) |
| Frontend | Next.js 15 (TypeScript, App Router) |
| Auth | JWT HMAC-SHA256 + BCrypt.Net-Next 4.0.3 |
| Encryption | AES-256-GCM (`IEncryptionService`) cho CCCD |
| Testing | xUnit + Moq + FluentAssertions (backend) / Jest + ts-jest (frontend) |
| Deploy | Docker + Nginx (docker-compose.prod.yml) |

---

## 2. CẤU TRÚC THƯ MỤC (tóm tắt)

```
D:\PHUONG_NAM\
├── PhuongNamCRM.sln
├── docker-compose.yml              ✅ Dev: API + SQL Server 2022
├── docker-compose.prod.yml         ✅ Production: API + Frontend + Nginx + SQL
├── Dockerfile.backend              ✅ Multi-stage, non-root user
├── nginx/nginx.conf                ✅ Reverse proxy, rate limit, security headers
├── PROJECT_SUMMARY.md             ✅ File này
├── 01_database_schema.md          ✅ Schema đầy đủ (29/05/2026)
├── 02_api_document.md             ✅ 35 API endpoints
├── 03_folder_structure.md         ✅ Folder structure đầy đủ
├── implementation-notes.html      ✅ Ghi chú quyết định kỹ thuật
│
├── src/
│   ├── PhuongNamCRM.API/          ✅ Entry point — port 8080
│   │   └── Controllers/
│   │       ├── AuthController.cs          ✅ login/refresh/logout/me
│   │       ├── AccountController.cs       ✅ GET/PATCH profile, POST change-password
│   │       ├── PropertiesController.cs    ✅ list/detail/updateStatus/update/statistics
│   │       ├── CustomersController.cs     ✅ list(CCCD masked)/detail(decrypt)/create/logActivity
│   │       ├── TransactionsController.cs  ✅ list/detail/create/updateStatus
│   │       ├── ProjectsController.cs      ✅ list/detail/create/addSubdivision
│   │       ├── CommissionsController.cs   ✅ list paged
│   │       ├── CampaignsController.cs     ✅ list/stats/detail/create/update/addLead/removeLead
│   │       └── DevController.cs           ✅ seed + seed-campaigns
│   │
│   ├── PhuongNamCRM.Application/  ✅ DTOs + Interfaces
│   │   ├── DTOs/AppDtos.cs        (tất cả 30+ DTOs — Property/Customer/Transaction/
│   │   │                           Project/Commission/Campaign/UserProfile/ChangePassword)
│   │   └── Interfaces/
│   │       ├── IRepositories.cs   (IPropertyRepo, ICustomerRepo, ITransactionRepo,
│   │       │                       IProjectRepo, IUserRepo, ICampaignRepo + filters)
│   │       ├── IAuthService.cs
│   │       └── IEncryptionService.cs  ✅ Encrypt/Decrypt/IsEncrypted
│   │
│   ├── PhuongNamCRM.Domain/       ✅ Entities + Enums
│   │   ├── Entities/              User, Role, Project, Subdivision, Property,
│   │   │                          PropertyType, ConstructionStatus, PropertyStatusHistory,
│   │   │                          Customer(CCCD encrypted), LeadSource, CustomerActivity,
│   │   │                          Transaction, PaymentSchedule, DiscountPolicy, Commission,
│   │   │                          Campaign, CampaignLead
│   │   └── Enums/SaleStatus.cs    SaleStatus, LeadStatus, TransactionStatus,
│   │                               ActivityType, CustomerPriority, CampaignStatus
│   │
│   └── PhuongNamCRM.Infrastructure/ ✅ EF Core + Repos + Security
│       ├── Persistence/
│       │   ├── AppDbContext.cs     Seed: Roles, PropertyTypes, ConstructionStatuses,
│       │   │                       LeadSources, 3 Users (BCrypt Admin@2025)
│       │   ├── Configurations/EntityConfigurations.cs
│       │   └── Migrations/         InitialCreate + AddCampaignModule (đã apply)
│       ├── Repositories/
│       │   ├── PropertyRepository.cs
│       │   ├── UserRepository.cs   (+ CustomerRepository — CCCD auto-encrypt/decrypt)
│       │   ├── TransactionRepository.cs  (+ ProjectRepository)
│       │   └── CampaignRepository.cs
│       └── Security/
│           ├── JwtTokenService.cs
│           ├── BcryptPasswordHasher.cs
│           ├── AuthService.cs
│           └── AesGcmEncryptionService.cs  ✅ AES-256-GCM, nonce 12B, tag 16B
│
├── tests/
│   └── PhuongNamCRM.Tests/         ✅ xUnit — 52 tests, 100% pass
│       ├── Security/
│       │   ├── AesGcmEncryptionServiceTests.cs  (15 tests)
│       │   └── JwtTokenServiceTests.cs          (10 tests)
│       ├── Repositories/
│       │   └── CustomerRepositoryTests.cs       (11 tests — InMemory DB)
│       └── Controllers/
│           └── CustomersControllerTests.cs      (10 tests — Moq)
│
└── frontend/                       ✅ Next.js 15 — port 3000
    ├── jest.config.ts              ✅ Jest + ts-jest + jsdom
    ├── src/__tests__/
    │   ├── utils.test.ts           ✅ 32 tests (fmtMoney/validators/truncate)
    │   └── api.test.ts             ✅ 16 tests (response/tokens/pagination)
    ├── src/lib/api.ts              ✅ authApi, accountApi, propertiesApi, customersApi,
    │                                  transactionsApi, commissionsApi, projectsApi, campaignsApi
    ├── src/components/Sidebar.tsx  ✅ 5 nhóm nav (Tổng quan/Bán hàng/Marketing/Quản lý/Hệ thống)
    └── src/app/(app)/
        ├── dashboard/   ✅ Real data stats + phân khu breakdown
        ├── gio-hang/    ✅ Grid+Table, filter, detail modal, status update
        ├── khach-hang/  ✅ Paged list, create modal (CCCD masked)
        ├── giao-dich/   ✅ Create TX + approval workflow inline
        ├── hoa-hong/    ✅ Commission list + stats
        ├── du-an/       ✅ Project cards + subdivision grid, tạo mới modal
        ├── leads/       ✅ Kanban board 6 giai đoạn + List view
        ├── chien-dich/  ✅ Real Campaign API, stats cards, bar chart theo kênh
        ├── phe-duyet/   ✅ 2-tab approve/reject workflow
        ├── bao-cao/     ✅ KPIs + Donut chart + Bar chart (SVG)
        └── cai-dat/     ✅ Profile (name/phone/avatar) + Bảo mật (đổi mật khẩu + strength bar)
```

---

## 3. TRẠNG THÁI HOÀN THÀNH

### ✅ Tất cả nice-to-have tasks đã xong (29/05/2026)

- [x] ~~EF Core Migration + DB tạo thành công~~ ✅
- [x] ~~Seed 3 users (GiamDoc/QuanLy/Sales) password Admin@2025~~ ✅
- [x] ~~Login page + AuthContext + Protected routes~~ ✅
- [x] ~~Kết nối Dashboard & Khách hàng với API thật~~ ✅
- [x] ~~TransactionRepository + TransactionsController~~ ✅
- [x] ~~ProjectsController + CommissionsController~~ ✅
- [x] ~~Trang /giao-dich, /hoa-hong, /du-an~~ ✅
- [x] ~~Trang /leads (Kanban), /chien-dich, /phe-duyet, /bao-cao~~ ✅
- [x] ~~Seed 50 lô Ecocity Premia (5 phân khu, giá thực tế)~~ ✅
- [x] ~~Campaign API~~ ✅ (Entity+Migration+Repo+Controller 7 endpoints+Frontend real data)
- [x] ~~RSA encryption CCCD nhạy cảm~~ ✅ (AES-256-GCM, IEncryptionService, auto encrypt/decrypt trong CustomerRepository)
- [x] ~~Docker production build + nginx~~ ✅ (Dockerfile.backend, frontend/Dockerfile, nginx.conf, docker-compose.prod.yml)
- [x] ~~Unit tests (xUnit backend, Jest frontend)~~ ✅ (52 xUnit: Encryption+JWT+Repo+Controller | 48 Jest: utils+api+pagination)
- [x] ~~Cài đặt tài khoản (đổi mật khẩu, profile)~~ ✅ (AccountController: GET/PATCH profile, POST change-password | Trang /cai-dat 2 tabs)

### 🔑 SQL Server: MSI\SQLEXPRESS (Windows Auth — local dev)

---

### 🚀 PRODUCTION READINESS ROADMAP (06/06/2026 →)
> Mục tiêu: nâng cấp từ demo/portfolio → sản phẩm doanh nghiệp thực tế

#### Phase 1 — Chức năng nghiệp vụ thiếu (Critical) 🔴
- [x] ~~**User Management**~~ ✅ — UsersController (GET/POST/PUT/PATCH toggle-active/POST reset-password) + Trang `/quan-ly-users` + Sidebar link
- [x] ~~**Commission Rules**~~ ✅ — Entity `CommissionRule` + Migration `AddCommissionRules` + `CommissionRuleRepository` (GetRateAsync với fallback) + `CommissionRulesController` (5 endpoints) + DTOs + Seed 5 rules (default+4 loại BĐS) + `TransactionRepository` dùng rate động
- [ ] **Export báo cáo** — Xuất Excel/PDF từ trang `/bao-cao`
  - Backend: endpoint `GET /reports/export?type=excel|pdf&from=...&to=...`
  - Thư viện: ClosedXML (Excel) + QuestPDF (PDF)

#### Phase 2 — Kỹ thuật & Bảo mật (Important) 🟡
- [x] ~~**Logging với Serilog**~~ ✅ — Bootstrap logger, `UseSerilogRequestLogging` (skip /health), file rolling daily 30 ngày, log level override cho EF/Microsoft
- [ ] **Secrets ra Environment Variables** — Không để JWT Secret, Encryption Key trong appsettings.json
  - Dùng `.env` file cho local, Docker secrets cho production
  - Update `docker-compose.prod.yml` dùng `environment:` section
- [ ] **HTTPS / SSL** — Cấu hình SSL certificate cho Nginx
  - Self-signed cho dev, Let's Encrypt cho production
  - Force redirect HTTP → HTTPS
- [ ] **Database Backup** — Chiến lược backup tự động
  - Script PowerShell/bash backup SQL Server daily
  - Lưu backup vào volume riêng trong Docker

#### Phase 3 — UX & Tính năng bổ sung (Nice-to-have) 🟢
- [ ] **Thông báo real-time** — Notify khi giao dịch được duyệt/từ chối
  - Backend: SignalR hub hoặc email notification (SMTP)
  - Frontend: toast + badge số thông báo trên navbar
- [ ] **Upload file** — Đính kèm hợp đồng PDF, ảnh lô đất
  - Backend: endpoint upload → lưu vào `/uploads` volume
  - Frontend: drag-and-drop file input trong Transaction detail
- [ ] **Tìm kiếm toàn cục** — Search bar tìm đồng thời Properties + Customers + Transactions
- [ ] **Mobile responsive** — Test và fix layout cho màn hình < 768px

#### Thứ tự ưu tiên thực hiện:
```
1. User Management      (Phase 1) — doanh nghiệp không thể tự quản lý nhân viên
2. Serilog Logging      (Phase 2) — không thể debug lỗi production
3. Commission Rules     (Phase 1) — nghiệp vụ không chính xác
4. Export báo cáo       (Phase 1) — yêu cầu phổ biến của mọi doanh nghiệp
5. Secrets/Env vars     (Phase 2) — bảo mật cần thiết trước khi go-live
6. HTTPS                (Phase 2) — bắt buộc cho production
7. DB Backup            (Phase 2) — tránh mất dữ liệu
8. Thông báo            (Phase 3) — UX tốt hơn
9. Upload file          (Phase 3) — lưu trữ tài liệu
10. Mobile responsive   (Phase 3) — đa thiết bị
```

## 4. KEY BUSINESS LOGIC

### CCCD Encryption (AES-256-GCM)
- **Format lưu DB:** `ENC:v1:{base64(nonce+ciphertext+tag)}`
- **Nonce:** 12 bytes ngẫu nhiên mỗi lần → semantic security
- **Auth Tag:** 16 bytes → phát hiện tampered data
- **List view:** luôn trả `***ENCRYPTED***`
- **Detail view:** giải mã theo phân quyền:
  - GiamDoc / QuanLy → luôn thấy
  - Sales → chỉ thấy nếu `AssignedSalesId == currentUserId`

### State Machine — SaleStatus
```
Available → Reserved → Deposited → Sold
Available → Locked
Reserved/Deposited/Locked → Available  (hủy)
```
> Implement trong `PropertiesController.UpdateStatus()` + auto đồng bộ khi Transaction Completed/Cancelled

### Transaction Business Logic
- Tạo Transaction → tự động: `Property.SaleStatus = Deposited` + tạo `Commission` record (rate 2%)
- Transaction `Completed` → `Property.SaleStatus = Sold`
- Transaction `Cancelled` → `Property.SaleStatus = Available`

### Account Security
- `POST /account/change-password` → verify current password → hash new → **xóa RefreshToken** → force re-login
- Frontend redirect `/login` sau 2.5 giây với toast

### Phân khu Ecocity Premia
- **London (LDN)** — 12 lô | **Paris (PAR)** — 10 lô | **Geneva (GNV)** — 8 lô
- **Milano (MI)** — 10 lô | **Madrid (MA)** — 10 lô
- Giá range: 1.8 – 15 tỷ VND

---

## 5. CẤU HÌNH & CREDENTIALS (DEV)

```
SQL Server (local):
  Server: MSI\SQLEXPRESS
  Database: PhuongNamCRM
  Auth: Windows Authentication

JWT:
  Secret: PhuongNam-Super-Secret-Key-2025-Min32Chars!!
  Issuer: phuongnam.vn
  ExpiryMinutes: 60

AES Encryption Key (appsettings.json):
  Encryption:Key = <32-byte base64>

Demo accounts (password: Admin@2025):
  giamdoc@phuongnam.vn  → GiamDoc
  quanly@phuongnam.vn   → QuanLy
  sales@phuongnam.vn    → Sales

Ports:
  Frontend: http://localhost:3000
  Backend:  http://localhost:8080
  Swagger:  http://localhost:8080/swagger
```

---

## 6. CÁC LỆNH QUAN TRỌNG

```powershell
# Backend
dotnet run --project src/PhuongNamCRM.API --urls "http://localhost:8080"

# Frontend
cd frontend; npm run dev

# Build check
dotnet build PhuongNamCRM.sln

# Tests
dotnet test tests/PhuongNamCRM.Tests/                    # 52 xUnit tests
cd frontend; npx jest src/__tests__/                     # 48 Jest tests

# Seed dữ liệu (idempotent)
Invoke-RestMethod -Uri "http://localhost:8080/api/v1/dev/seed" -Method POST
Invoke-RestMethod -Uri "http://localhost:8080/api/v1/dev/seed-campaigns" -Method POST

# EF Migrations
dotnet ef migrations add <TenMigration> --project src/PhuongNamCRM.Infrastructure --startup-project src/PhuongNamCRM.API
dotnet ef database update --project src/PhuongNamCRM.Infrastructure --startup-project src/PhuongNamCRM.API

# Docker production
docker-compose -f docker-compose.prod.yml up -d --build
```

---

## 7. API ENDPOINTS (35 endpoints)

| Method | Endpoint | Auth | Mô tả |
|---|---|---|---|
| POST | `/auth/login` | ❌ | Đăng nhập |
| POST | `/auth/refresh-token` | ❌ | Làm mới token |
| POST | `/auth/logout` | ✅ | Đăng xuất |
| GET | `/auth/me` | ✅ | Thông tin user |
| GET | `/account/profile` | ✅ | Xem profile |
| PATCH | `/account/profile` | ✅ | Cập nhật name/phone/avatar |
| POST | `/account/change-password` | ✅ | Đổi mật khẩu (invalidate refresh token) |
| GET | `/properties` | ✅ | Danh sách lô (filter+paged) |
| GET | `/properties/{id}` | ✅ | Chi tiết + lịch sử trạng thái |
| PATCH | `/properties/{id}/status` | QuanLy/GiamDoc | Cập nhật trạng thái |
| PUT | `/properties/{id}` | QuanLy/GiamDoc | Cập nhật giá/tiến độ |
| GET | `/properties/statistics` | ✅ | Thống kê theo phân khu |
| GET | `/customers` | ✅ | Danh sách (CCCD masked) |
| GET | `/customers/{id}` | ✅ | Chi tiết (CCCD decrypt theo quyền) |
| POST | `/customers` | ✅ | Tạo mới (CCCD auto-encrypt) |
| PUT | `/customers/{id}` | ✅ | Cập nhật |
| POST | `/customers/{id}/activities` | ✅ | Ghi nhật ký |
| GET | `/transactions` | ✅ | Danh sách (filter+paged) |
| GET | `/transactions/{id}` | ✅ | Chi tiết |
| POST | `/transactions` | ✅ | Tạo + auto Commission + SaleStatus |
| PATCH | `/transactions/{id}/status` | QuanLy/GiamDoc | Duyệt/Từ chối/Hoàn tất |
| GET | `/projects` | ✅ | Danh sách dự án |
| GET | `/projects/{id}` | ✅ | Chi tiết + phân khu |
| POST | `/projects` | QuanLy/GiamDoc | Tạo dự án |
| POST | `/projects/{id}/subdivisions` | QuanLy/GiamDoc | Thêm phân khu |
| GET | `/commissions` | ✅ | Danh sách hoa hồng |
| GET | `/campaigns` | ✅ | Danh sách chiến dịch |
| GET | `/campaigns/stats` | ✅ | Thống kê + by channel |
| GET | `/campaigns/{id}` | ✅ | Chi tiết + leads |
| POST | `/campaigns` | ✅ | Tạo chiến dịch |
| PATCH | `/campaigns/{id}` | ✅ | Cập nhật chiến dịch |
| POST | `/campaigns/{id}/leads` | ✅ | Thêm lead |
| DELETE | `/campaigns/{id}/leads/{cId}` | ✅ | Xóa lead |
| POST | `/dev/seed` | ❌ Dev | Seed Ecocity Premia data |
| POST | `/dev/seed-campaigns` | ❌ Dev | Seed 5 chiến dịch mẫu |

> Base URL: `http://localhost:8080/api/v1`  
> Response format: `{ success, message?, data?, timestamp }`

---

## 8. PACKAGES

### Backend
| Project | Package |
|---|---|
| Infrastructure | EF Core SqlServer 9.0.4, EF Core Design 9.0.4, BCrypt.Net-Next 4.0.3 |
| API | JwtBearer 9.0.4, Swashbuckle 7.3.1 |
| Tests | xUnit, Moq 4.20.72, FluentAssertions 6.12.1, EF InMemory 9.0.4 |

### Frontend
| Package | Mục đích |
|---|---|
| axios | HTTP client |
| jest + ts-jest | Unit testing |
| @testing-library/jest-dom | DOM matchers |
