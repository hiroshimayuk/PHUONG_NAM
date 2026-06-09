# FOLDER STRUCTURE — PHƯƠNG NAM CRM
## Trạng thái thực tế tính đến 29/05/2026

> **Kiến trúc:** Repository Pattern (không dùng CQRS/MediatR)  
> **Backend:** `http://localhost:8080` | **Frontend:** `http://localhost:3000`  
> **Tất cả nice-to-have tasks đã hoàn thành** ✅

---

```
D:\PHUONG_NAM\
│
├── 📄 PhuongNamCRM.sln
├── 📄 docker-compose.yml              ✅ Dev: API + SQL Server 2022
├── 📄 docker-compose.prod.yml         ✅ Production: API + Frontend + Nginx + SQL
├── 📄 Dockerfile.backend              ✅ Multi-stage, non-root user, healthcheck
├── 📄 .env.production.example         ✅ Template biến môi trường production
├── 📄 PROJECT_SUMMARY.md              ✅ Context đầy đủ cho AI
├── 📄 01_database_schema.md           ✅ Schema thực tế (cập nhật 29/05/2026)
├── 📄 02_api_document.md              ✅ API endpoints thực tế (35 endpoints)
├── 📄 03_folder_structure.md          ✅ File này
│
├── 📁 nginx/
│   └── 📄 nginx.conf                  ✅ Reverse proxy, rate limiting, security headers,
│                                          static cache cho Next.js
│
├── 📁 src/
│   │
│   ├── 📁 PhuongNamCRM.API/           ✅ Entry Point — port 8080
│   │   ├── 📄 Program.cs              ✅ DI, JWT, CORS, Swagger, healthcheck,
│   │   │                                  auto-migration on startup
│   │   ├── 📄 appsettings.json        ✅ MSI\SQLEXPRESS, JWT HMAC-SHA256,
│   │   │                                  Encryption:Key (AES-256-GCM)
│   │   │
│   │   └── 📁 Controllers/
│   │       ├── 📄 ApiResponse.cs           ✅ Wrapper { success, message, data, timestamp }
│   │       ├── 📄 AuthController.cs        ✅ /login, /refresh-token, /logout, /me
│   │       ├── 📄 AccountController.cs     ✅ GET /profile, PATCH /profile,
│   │       │                                  POST /change-password (invalidate refresh token)
│   │       ├── 📄 PropertiesController.cs  ✅ list, detail, updateStatus, update, statistics
│   │       ├── 📄 CustomersController.cs   ✅ list (CCCD masked), detail (CCCD decrypt by role),
│   │       │                                  create (CCCD encrypt), logActivity
│   │       ├── 📄 TransactionsController.cs ✅ list, detail, create, updateStatus
│   │       ├── 📄 ProjectsController.cs    ✅ list, detail, create, addSubdivision
│   │       ├── 📄 CommissionsController.cs ✅ list (paged)
│   │       ├── 📄 CampaignsController.cs   ✅ list, stats, detail, create, update,
│   │       │                                  addLead, removeLead
│   │       └── 📄 DevController.cs         ✅ POST /dev/seed, POST /dev/seed-campaigns
│   │
│   ├── 📁 PhuongNamCRM.Application/   ✅ DTOs + Interfaces
│   │   │
│   │   ├── 📁 DTOs/
│   │   │   └── 📄 AppDtos.cs          ✅ Tất cả DTOs trong 1 file:
│   │   │       │                         PropertyListItemDto, PropertyDetailDto,
│   │   │       │                         CustomerListItemDto, CreateCustomerDto,
│   │   │       │                         TransactionListItemDto, TransactionDetailDto,
│   │   │       │                         PaymentScheduleDto, CommissionDto,
│   │   │       │                         ProjectListItemDto, SubdivisionDto,
│   │   │       │                         CreateProjectDto, CreateSubdivisionDto,
│   │   │       │                         CampaignListItemDto, CampaignDetailDto,
│   │   │       │                         CreateCampaignDto, UpdateCampaignDto,
│   │   │       │                         CampaignStatsDto, ChannelStatsDto,
│   │   │       │                         UserProfileDto, UpdateProfileDto,
│   │   │       │                         ChangePasswordDto,
│   │   │       └──                       PagedResultDto<T>, LoginDto, RefreshTokenDto,
│   │   │                                 CreateTransactionDto, ApproveTransactionDto
│   │   │
│   │   └── 📁 Interfaces/
│   │       ├── 📄 IRepositories.cs    ✅ Tất cả interfaces + Filter records:
│   │       │                             IPropertyRepository, ICustomerRepository,
│   │       │                             ITransactionRepository, IProjectRepository,
│   │       │                             IUserRepository (+ UpdateProfileAsync, ChangePasswordAsync),
│   │       │                             ICampaignRepository,
│   │       │                             PropertyFilter, CustomerFilter,
│   │       │                             TransactionFilter, CampaignFilter,
│   │       │                             PropertyStatsSummary, CampaignStatsSummary
│   │       ├── 📄 IAuthService.cs     ✅ Login, RefreshToken, Logout
│   │       └── 📄 IEncryptionService.cs ✅ Encrypt(string), Decrypt(string?), IsEncrypted(string?)
│   │
│   ├── 📁 PhuongNamCRM.Domain/        ✅ Entities + Enums (thuần C#, không dependency)
│   │   │
│   │   ├── 📁 Entities/
│   │   │   ├── 📄 User.cs             ✅ UserId, FullName, Email, PasswordHash,
│   │   │   │                              PhoneNumber, AvatarUrl, Role, RefreshToken
│   │   │   ├── 📄 Role.cs             ✅ RoleId, RoleName, Description
│   │   │   ├── 📄 Project.cs          ✅ ProjectId, ProjectCode, ProjectName, Location, Subdivisions
│   │   │   ├── 📄 Property.cs         ✅ + PropertyType, ConstructionStatus, PropertyStatusHistory
│   │   │   ├── 📄 Customer.cs         ✅ + LeadSource, CustomerActivity
│   │   │   │                              IdentityNumber được mã hóa AES-256-GCM
│   │   │   ├── 📄 Transaction.cs      ✅ + PaymentSchedule, DiscountPolicy, Commission
│   │   │   └── 📄 Campaign.cs         ✅ Campaign + CampaignLead (n:n với Customer)
│   │   │
│   │   └── 📁 Enums/
│   │       └── 📄 SaleStatus.cs       ✅ SaleStatus, LeadStatus, TransactionStatus,
│   │                                     ActivityType, CustomerPriority, CampaignStatus
│   │
│   └── 📁 PhuongNamCRM.Infrastructure/ ✅ EF Core + Repositories + Security
│       │
│       ├── 📄 DependencyInjection.cs  ✅ Đăng ký tất cả services:
│       │                                  Repositories, AuthService, JwtTokenService,
│       │                                  BcryptPasswordHasher, AesGcmEncryptionService (Singleton)
│       │
│       ├── 📁 Persistence/
│       │   ├── 📄 AppDbContext.cs      ✅ DbContext + OnModelCreating + Seed data:
│       │   │                              Roles, PropertyTypes, ConstructionStatuses,
│       │   │                              LeadSources, 3 Users (BCrypt Admin@2025)
│       │   │
│       │   ├── 📁 Configurations/
│       │   │   └── 📄 EntityConfigurations.cs  ✅ Fluent API cho tất cả entities
│       │   │
│       │   └── 📁 Migrations/         ✅ InitialCreate + AddCampaignModule (đã apply)
│       │
│       ├── 📁 Repositories/
│       │   ├── 📄 PropertyRepository.cs    ✅ GetPaged (filter+sort), GetById,
│       │   │                                GetByIdWithHistory, UpdateStatus (+history),
│       │   │                                GetStatisticsBySubdivision, UpdateAsync
│       │   ├── 📄 UserRepository.cs        ✅ UserRepository + CustomerRepository (cùng file):
│       │   │                                — UserRepo: GetByEmail, GetById, UpdateRefreshToken,
│       │   │                                  GetSalesUsers, UpdateProfileAsync, ChangePasswordAsync
│       │   │                                — CustomerRepo: GetPagedAsync (CCCD masked),
│       │   │                                  GetByIdAsync (CCCD decrypt), CreateAsync (CCCD encrypt),
│       │   │                                  UpdateAsync (re-encrypt if changed), AddActivity
│       │   ├── 📄 TransactionRepository.cs ✅ + ProjectRepository (cùng file):
│       │   │                                GetPaged, Create (auto Commission+SaleStatus),
│       │   │                                UpdateStatus, GetByCustomerId,
│       │   │                                GetCommissionsPaged, ProjectCRUD, AddSubdivision
│       │   └── 📄 CampaignRepository.cs    ✅ GetPagedAsync, GetByIdAsync, GetByIdWithLeadsAsync,
│       │                                    CreateAsync, UpdateAsync, AddLeadAsync,
│       │                                    RemoveLeadAsync, GetStatsAsync
│       │
│       └── 📁 Security/
│           ├── 📄 JwtTokenService.cs          ✅ HMAC-SHA256 JWT, GenerateRefreshToken
│           ├── 📄 BcryptPasswordHasher.cs     ✅ BCrypt.Net-Next 4.0.3
│           ├── 📄 AuthService.cs              ✅ ValidateCredentials, GenerateTokens
│           └── 📄 AesGcmEncryptionService.cs  ✅ AES-256-GCM, nonce 12 bytes, auth tag 16 bytes,
│                                                  format: "ENC:v1:{base64(nonce+cipher+tag)}"
│
├── 📁 tests/
│   └── 📁 PhuongNamCRM.Tests/         ✅ xUnit — 52 tests, 100% pass
│       ├── 📁 Security/
│       │   ├── 📄 AesGcmEncryptionServiceTests.cs  ✅ 15 tests: encrypt/decrypt/tamper/config
│       │   └── 📄 JwtTokenServiceTests.cs          ✅ 10 tests: generate/validate/tampered
│       ├── 📁 Repositories/
│       │   └── 📄 CustomerRepositoryTests.cs       ✅ 11 tests: CCCD encrypt/decrypt/mask/filter
│       └── 📁 Controllers/
│           └── 📄 CustomersControllerTests.cs      ✅ 10 tests: GetAll/GetById/Create/LogActivity
│
└── 📁 frontend/                        ✅ Next.js 15 — port 3000
    ├── 📄 .env.local                   ✅ NEXT_PUBLIC_API_URL=http://localhost:8080
    ├── 📄 next.config.ts               ✅ standalone output (production Docker)
    ├── 📄 Dockerfile                   ✅ Multi-stage, non-root user
    ├── 📄 jest.config.ts               ✅ Jest + jsdom + @testing-library
    ├── 📄 jest.setup.ts                ✅ @testing-library/jest-dom
    └── 📁 src/
        ├── 📁 __tests__/              ✅ Jest — 48 tests, 100% pass
        │   ├── 📄 utils.test.ts       ✅ 32 tests: fmtMoney, soldPct, calcCpl,
        │   │                              statusBadge, validators, truncate
        │   └── 📄 api.test.ts         ✅ 16 tests: API response parsing, auth tokens,
        │                                  pagination, query builder
        │
        ├── 📁 app/
        │   ├── 📄 globals.css          ✅ Design system: CSS variables dark mode,
        │   │                              cards, badges, tables, buttons, modals,
        │   │                              forms, sidebar, stat-cards, filter-bar
        │   ├── 📄 layout.tsx           ✅ RootLayout + AuthProvider wrapper
        │   ├── 📄 page.tsx             ✅ redirect → /dashboard
        │   │
        │   ├── 📁 login/
        │   │   └── 📄 page.tsx         ✅ 2-cột: branding trái + form phải
        │   │                              Demo accounts quickfill (3 roles)
        │   │
        │   └── 📁 (app)/              # Protected group — yêu cầu JWT
        │       ├── 📄 layout.tsx       ✅ Auth guard (redirect /login nếu chưa đăng nhập)
        │       │
        │       ├── 📁 dashboard/
        │       │   └── 📄 page.tsx     ✅ Real data: stats từ propertiesApi.statistics(),
        │       │                          customerCount, Giỏ hàng donut, phân khu table
        │       │
        │       ├── 📁 gio-hang/
        │       │   └── 📄 page.tsx     ✅ KPI strip, Grid/Table view toggle
        │       │                          Filter: search+phânkhu+loại+trạngthái+giá
        │       │                          Property cards, detail modal, status update
        │       │
        │       ├── 📁 khach-hang/
        │       │   └── 📄 page.tsx     ✅ Paged table + debounced search
        │       │                          Filter status/priority, Create modal (POST API)
        │       │                          CCCD hiển thị ***ENCRYPTED*** trong danh sách
        │       │
        │       ├── 📁 giao-dich/
        │       │   └── 📄 page.tsx     ✅ Paged list + filter status
        │       │                          Create modal: chọn lô+khách, giá, lịch 3 đợt auto
        │       │                          Approval workflow inline
        │       │
        │       ├── 📁 hoa-hong/
        │       │   └── 📄 page.tsx     ✅ Commission list + stats tổng/chờ/đã trả
        │       │
        │       ├── 📁 du-an/
        │       │   └── 📄 page.tsx     ✅ Project cards, subdivision grid, tạo mới modal
        │       │
        │       ├── 📁 leads/
        │       │   └── 📄 page.tsx     ✅ Kanban board 6 giai đoạn + List view toggle
        │       │
        │       ├── 📁 chien-dich/
        │       │   └── 📄 page.tsx     ✅ Campaign table (real API), stats cards,
        │       │                          bar chart theo kênh, tạo chiến dịch modal
        │       │
        │       ├── 📁 phe-duyet/
        │       │   └── 📄 page.tsx     ✅ 2 tabs: Chờ duyệt / Đã duyệt
        │       │                          Approve/Reject/Complete inline actions
        │       │
        │       ├── 📁 bao-cao/
        │       │   └── 📄 page.tsx     ✅ KPI cards, donut chart, bar chart phân khu
        │       │
        │       └── 📁 cai-dat/
        │           └── 📄 page.tsx     ✅ 2 tabs:
        │                                  — Thông tin cá nhân (name/phone/avatar + preview)
        │                                  — Bảo mật (đổi mật khẩu: strength bar, show/hide,
        │                                    auto-logout sau đổi thành công)
        │
        ├── 📁 contexts/
        │   └── 📄 AuthContext.tsx      ✅ AuthProvider, useAuth hook
        │                                  Session restore từ localStorage
        │
        ├── 📁 lib/
        │   └── 📄 api.ts              ✅ Axios instance + interceptors (auto Bearer, auto 401 redirect)
        │                                  authApi, accountApi, propertiesApi, customersApi,
        │                                  transactionsApi, commissionsApi, projectsApi, campaignsApi
        │
        └── 📁 components/
            └── 📄 Sidebar.tsx          ✅ Sidebar với navGroups:
                                            Tổng quan (Dashboard)
                                            Bán hàng (Giỏ hàng, Khách hàng, Giao dịch, Hoa hồng)
                                            Marketing (Chiến dịch, Leads)
                                            Quản lý (Dự án, Phê duyệt, Báo cáo)
                                            Hệ thống (Cài đặt → /cai-dat)
```

---

## Database (MSI\SQLEXPRESS — PhuongNamCRM)

### Bảng đã có (Migrations đã apply: InitialCreate + AddCampaignModule)

| Bảng | Ghi chú |
|---|---|
| `Roles` | Seeded: GiamDoc, QuanLy, Sales, Marketing |
| `Users` | Seeded: 3 users (Admin@2025 BCrypt hash) |
| `Projects` | Seeded: Ecocity Premia (ECO01) |
| `Subdivisions` | Seeded: London, Paris, Geneva, Milano, Madrid |
| `PropertyTypes` | Seeded: BT, NP, CH, LO |
| `ConstructionStatuses` | Seeded: 5 trạng thái |
| `LeadSources` | Seeded: 5 nguồn |
| `Properties` | **50 lô mẫu** (DevController.seed) |
| `PropertyStatusHistories` | Tự động khi update status |
| `Customers` | **8 khách hàng mẫu** — IdentityNumber AES-256-GCM |
| `CustomerActivities` | Nhật ký chăm sóc |
| `DiscountPolicies` | Chính sách chiết khấu |
| `Transactions` | Giao dịch |
| `PaymentSchedules` | Lịch thanh toán |
| `Commissions` | Auto-tạo khi tạo Transaction (rate 2%) |
| `Campaigns` | **5 chiến dịch mẫu** (DevController.seed-campaigns) |
| `CampaignLeads` | Junction: Campaigns ↔ Customers |

---

## Lệnh chạy

```powershell
# Backend (dev)
dotnet run --project src/PhuongNamCRM.API --urls "http://localhost:8080"

# Frontend (dev)
cd frontend; npm run dev

# Chạy tests
dotnet test tests/PhuongNamCRM.Tests/                     # 52 xUnit tests
cd frontend; npx jest src/__tests__/                      # 48 Jest tests

# Seed dữ liệu mẫu
Invoke-RestMethod -Uri "http://localhost:8080/api/v1/dev/seed" -Method POST
Invoke-RestMethod -Uri "http://localhost:8080/api/v1/dev/seed-campaigns" -Method POST

# Production (Docker)
docker-compose -f docker-compose.prod.yml up -d --build
```

---

## NuGet Packages thực tế

| Package | Phiên bản | Mục đích |
|---|---|---|
| `Microsoft.EntityFrameworkCore.SqlServer` | 9.0.4 | ORM |
| `Microsoft.EntityFrameworkCore.Design` | 9.0.4 | EF Migrations |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 9.0.4 | JWT Auth |
| `BCrypt.Net-Next` | 4.0.3 | Hash mật khẩu |
| `Swashbuckle.AspNetCore` | 7.3.1 | Swagger UI |

### Test packages (PhuongNamCRM.Tests)

| Package | Phiên bản | Mục đích |
|---|---|---|
| `xunit` | 2.9.x | Test framework |
| `Moq` | 4.20.72 | Mocking |
| `FluentAssertions` | 6.12.1 | Readable assertions |
| `Microsoft.EntityFrameworkCore.InMemory` | 9.0.4 | InMemory DB cho tests |
| `Microsoft.AspNetCore.Mvc.Testing` | 9.0.4 | Integration tests |

---

## Tài khoản hệ thống

| Email | Password | Vai trò |
|---|---|---|
| `giamdoc@phuongnam.vn` | `Admin@2025` | Giám Đốc |
| `quanly@phuongnam.vn` | `Admin@2025` | Quản Lý |
| `sales@phuongnam.vn` | `Admin@2025` | Sales |
