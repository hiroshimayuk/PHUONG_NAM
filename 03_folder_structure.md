# FOLDER STRUCTURE — PHƯƠNG NAM CRM
## Trạng thái thực tế tính đến 21/05/2026

> **Kiến trúc thực tế:** Repository Pattern (không dùng CQRS/MediatR như thiết kế ban đầu)
> **Backend:** `http://localhost:8080` | **Frontend:** `http://localhost:3000`

---

```
D:\PHUONG_NAM\
│
├── 📄 PhuongNamCRM.sln
├── 📄 docker-compose.yml              ✅ API + SQL Server 2022
├── 📄 PROJECT_SUMMARY.md              ✅ Context đầy đủ cho AI
├── 📄 01_database_schema.md           ✅ Schema thực tế
├── 📄 02_api_document.md              ✅ API endpoints thực tế
├── 📄 03_folder_structure.md          ✅ File này
│
├── 📁 src/
│   │
│   ├── 📁 PhuongNamCRM.API/           ✅ Entry Point — đang chạy port 8080
│   │   ├── 📄 Program.cs              ✅ DI, JWT, CORS, Swagger
│   │   ├── 📄 appsettings.json        ✅ MSI\SQLEXPRESS, JWT HMAC-SHA256
│   │   ├── 📄 Dockerfile              ✅ Multi-stage build
│   │   │
│   │   └── 📁 Controllers/
│   │       ├── 📄 ApiResponse.cs           ✅ Wrapper { success, message, data, timestamp }
│   │       ├── 📄 AuthController.cs        ✅ /login, /refresh-token, /logout, /me
│   │       ├── 📄 PropertiesController.cs  ✅ list, detail, updateStatus, statistics
│   │       ├── 📄 CustomersController.cs   ✅ list (paged+filter), create, logActivity
│   │       ├── 📄 TransactionsController.cs ✅ list, detail, create, updateStatus
│   │       ├── 📄 ProjectsController.cs    ✅ list, detail, create, addSubdivision
│   │       ├── 📄 CommissionsController.cs ✅ list (paged)
│   │       └── 📄 DevController.cs         ✅ POST /dev/seed (Development only)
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
│   │   │       │                         PagedResultDto<T>, LoginDto, RefreshTokenDto,
│   │   │       └──                       CreateTransactionDto, ApproveTransactionDto
│   │   │
│   │   └── 📁 Interfaces/
│   │       ├── 📄 IRepositories.cs    ✅ Tất cả interfaces + Filter records:
│   │       │                             IPropertyRepository, ICustomerRepository,
│   │       │                             ITransactionRepository, IProjectRepository,
│   │       │                             IUserRepository,
│   │       │                             PropertyFilter, CustomerFilter,
│   │       │                             TransactionFilter, PropertyStatsSummary
│   │       └── 📄 IAuthService.cs     ✅ Login, RefreshToken, Logout
│   │
│   ├── 📁 PhuongNamCRM.Domain/        ✅ Entities + Enums (thuần C#, không dependency)
│   │   │
│   │   ├── 📁 Entities/
│   │   │   ├── 📄 User.cs             ✅ UserId, FullName, Email, PasswordHash, Role, RefreshToken
│   │   │   ├── 📄 Role.cs             ✅ RoleId, RoleName, Description
│   │   │   ├── 📄 Project.cs          ✅ ProjectId, ProjectCode, ProjectName, Location, Subdivisions
│   │   │   ├── 📄 Property.cs         ✅ + PropertyType, ConstructionStatus, PropertyStatusHistory
│   │   │   ├── 📄 Customer.cs         ✅ + LeadSource, CustomerActivity
│   │   │   └── 📄 Transaction.cs      ✅ + PaymentSchedule, DiscountPolicy, Commission
│   │   │
│   │   └── 📁 Enums/
│   │       └── 📄 SaleStatus.cs       ✅ SaleStatus, LeadStatus, TransactionStatus,
│   │                                     ActivityType, CustomerPriority
│   │
│   └── 📁 PhuongNamCRM.Infrastructure/ ✅ EF Core + Repositories + Security
│       │
│       ├── 📄 DependencyInjection.cs  ✅ Đăng ký tất cả services vào IServiceCollection
│       │
│       ├── 📁 Persistence/
│       │   ├── 📄 AppDbContext.cs      ✅ DbContext + OnModelCreating + Seed data:
│       │   │                              Roles (GiamDoc/QuanLy/Sales/Marketing)
│       │   │                              PropertyTypes (BT/NP/CH/LO)
│       │   │                              ConstructionStatuses (5 trạng thái)
│       │   │                              LeadSources (Facebook/Zalo/GioiThieu/LandingPage/Event)
│       │   │                              3 Users với BCrypt hash của Admin@2025
│       │   │
│       │   ├── 📁 Configurations/
│       │   │   └── 📄 EntityConfigurations.cs  ✅ Fluent API cho 15 entities
│       │   │                                      (PK, indexes, relationships, FK explicit)
│       │   │
│       │   └── 📁 Migrations/         ✅ EF Core migrations (InitialCreate đã apply)
│       │
│       ├── 📁 Repositories/
│       │   ├── 📄 PropertyRepository.cs   ✅ GetPaged (filter+sort), GetById,
│       │   │                                GetByIdWithHistory, UpdateStatus (+ history),
│       │   │                                GetStatisticsBySubdivision, UpdateAsync
│       │   ├── 📄 UserRepository.cs       ✅ UserRepository + CustomerRepository (cùng file)
│       │   │                                GetByEmail, GetById, UpdateRefreshToken,
│       │   │                                GetSalesUsers, GetPagedCustomers, CreateCustomer,
│       │   │                                AddActivity
│       │   └── 📄 TransactionRepository.cs ✅ TransactionRepository + ProjectRepository:
│       │                                    GetPaged (filter), Create (auto Commission),
│       │                                    UpdateStatus, GetByCustomerId,
│       │                                    GetCommissionsPaged, GetTotalCommissionsCount,
│       │                                    ProjectCRUD, AddSubdivision
│       │
│       └── 📁 Security/
│           ├── 📄 JwtTokenService.cs      ✅ HMAC-SHA256 JWT (không phải RSA)
│           ├── 📄 BcryptPasswordHasher.cs ✅ BCrypt.Net-Next 4.0.3
│           └── 📄 AuthService.cs          ✅ ValidateCredentials, GenerateTokens
│
└── 📁 frontend/                        ✅ Next.js 16.2.4 — đang chạy port 3000
    ├── 📄 .env.local                   ✅ NEXT_PUBLIC_API_URL=http://localhost:8080
    └── 📁 src/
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
        │   │                              Password toggle, loading spinner
        │   │
        │   └── 📁 (app)/              # Protected group — yêu cầu JWT
        │       ├── 📄 layout.tsx       ✅ Auth guard (redirect /login nếu chưa đăng nhập)
        │       │                          Loading spinner khi kiểm tra session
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
        │       │
        │       ├── 📁 giao-dich/
        │       │   └── 📄 page.tsx     ✅ Paged list + filter status
        │       │                          Create modal: chọn lô+khách, giá, lịch 3 đợt auto
        │       │                          Approval workflow inline: Draft→PendingApproval
        │       │                          →Approved→Completed / Cancelled
        │       │
        │       ├── 📁 hoa-hong/
        │       │   └── 📄 page.tsx     ✅ Commission list paged
        │       │                          Stats: tổng/chờ/đã trả/tỷ lệ TB
        │       │
        │       ├── 📁 du-an/
        │       │   └── 📄 page.tsx     ✅ Project cards (click → detail)
        │       │                          Subdivision cards grid (LDN/PAR/GNV/MI/MA)
        │       │                          Tạo dự án + thêm phân khu modal
        │       │
        │       ├── 📁 leads/
        │       │   └── 📄 page.tsx     ✅ Kanban board 6 giai đoạn (New→ClosedWon)
        │       │                          Toggle Kanban/List view, search debounced
        │       │
        │       ├── 📁 chien-dich/
        │       │   └── 📄 page.tsx     ✅ Campaign table (mock data frontend)
        │       │                          Lead source bar chart, chi phí/lead
        │       │
        │       ├── 📁 phe-duyet/
        │       │   └── 📄 page.tsx     ✅ 2 tabs: Chờ duyệt / Đã duyệt
        │       │                          Approve/Reject/Complete inline actions
        │       │
        │       └── 📁 bao-cao/
        │           └── 📄 page.tsx     ✅ KPI cards (doanh thu/hấp thụ/giá TB/hoa hồng)
        │                                  Donut chart SVG (giỏ hàng by status)
        │                                  Bar chart (doanh thu theo phân khu)
        │                                  Bảng chi tiết + progress bar hấp thụ
        │
        ├── 📁 contexts/
        │   └── 📄 AuthContext.tsx      ✅ AuthProvider, useAuth hook
        │                                  Session restore từ localStorage
        │                                  login(), logout(), isAuthenticated
        │
        └── 📁 lib/
            └── 📄 api.ts              ✅ Axios instance với interceptors:
                                          - Auto inject Bearer token
                                          - Auto redirect /login on 401
                                          authApi, propertiesApi, customersApi,
                                          transactionsApi, commissionsApi, projectsApi
```

---

## Database (MSI\SQLEXPRESS — PhuongNamCRM)

### Bảng đã có (EF Core Migrations đã apply)

| Bảng | Ghi chú |
|---|---|
| `Roles` | Seeded: GiamDoc, QuanLy, Sales, Marketing |
| `Users` | Seeded: 3 users (Admin@2025 BCrypt hash) |
| `Projects` | Seeded: Ecocity Premia (ECO01) |
| `Subdivisions` | Seeded: London, Paris, Geneva, Milano, Madrid |
| `PropertyTypes` | Seeded: BT, NP, CH, LO |
| `ConstructionStatuses` | Seeded: 5 trạng thái |
| `LeadSources` | Seeded: 5 nguồn |
| `Properties` | **50 lô mẫu** (DevController.seed) — giá thực tế |
| `PropertyStatusHistories` | Tự động khi update status |
| `Customers` | **8 khách hàng mẫu** (DevController.seed) |
| `CustomerActivities` | Nhật ký chăm sóc |
| `DiscountPolicies` | Chính sách chiết khấu |
| `Transactions` | Giao dịch |
| `PaymentSchedules` | Lịch thanh toán |
| `Commissions` | Auto-tạo khi tạo Transaction (rate 2%) |

---

## Lệnh chạy

```powershell
# Backend
dotnet run --project src/PhuongNamCRM.API --urls "http://localhost:8080"

# Frontend
cd frontend && npm run dev

# Seed dữ liệu mẫu (chỉ lần đầu, idempotent)
Invoke-RestMethod -Uri "http://localhost:8080/api/v1/dev/seed" -Method POST
```

---

## NuGet Packages thực tế

| Package | Phiên bản | Mục đích |
|---|---|---|
| `Microsoft.EntityFrameworkCore.SqlServer` | 9.0.4 | ORM |
| `Microsoft.EntityFrameworkCore.Design` | 9.0.4 | EF Migrations |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 9.0.4 | JWT Auth |
| `BCrypt.Net-Next` | 4.0.3 | Hash mật khẩu |
| `System.IdentityModel.Tokens.Jwt` | (transitive) | Token generation |
| `Swashbuckle.AspNetCore` | 7.3.1 | Swagger UI |
| `FluentValidation.AspNetCore` | 11.3.0 | Validation (cài sẵn, chưa dùng) |

---

## Tài khoản hệ thống

| Email | Password | Vai trò |
|---|---|---|
| `giamdoc@phuongnam.vn` | `Admin@2025` | Giám Đốc |
| `quanly@phuongnam.vn` | `Admin@2025` | Quản Lý |
| `sales@phuongnam.vn` | `Admin@2025` | Sales |
