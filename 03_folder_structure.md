# FOLDER STRUCTURE — PHƯƠNG NAM CRM BACKEND
## C# .NET Core — Clean Architecture + RESTful API

---

```
PhuongNamCRM/
│
├── 📄 docker-compose.yml              # Orchestration: API + SQL Server
├── 📄 docker-compose.override.yml     # Dev overrides
├── 📄 .env                            # Biến môi trường (không commit)
├── 📄 .gitignore
├── 📄 README.md
│
├── 📁 src/
│   │
│   ├── 📁 PhuongNamCRM.API            # ← Tầng trình bày (Entry Point)
│   │   ├── 📄 Program.cs
│   │   ├── 📄 appsettings.json
│   │   ├── 📄 appsettings.Development.json
│   │   ├── 📄 Dockerfile
│   │   │
│   │   ├── 📁 Controllers/
│   │   │   ├── 📄 AuthController.cs
│   │   │   ├── 📄 PropertiesController.cs
│   │   │   ├── 📄 CustomersController.cs
│   │   │   ├── 📄 TransactionsController.cs
│   │   │   ├── 📄 CampaignsController.cs
│   │   │   ├── 📄 ReportsController.cs
│   │   │   └── 📄 UsersController.cs
│   │   │
│   │   ├── 📁 Middleware/
│   │   │   ├── 📄 ExceptionHandlingMiddleware.cs  # Global error handler
│   │   │   ├── 📄 RequestLoggingMiddleware.cs
│   │   │   └── 📄 RateLimitingMiddleware.cs
│   │   │
│   │   └── 📁 Extensions/
│   │       ├── 📄 ServiceCollectionExtensions.cs  # DI registration
│   │       ├── 📄 JwtExtensions.cs                # RSA JWT config
│   │       └── 📄 SwaggerExtensions.cs
│   │
│   ├── 📁 PhuongNamCRM.Application    # ← Tầng nghiệp vụ (Business Logic)
│   │   │
│   │   ├── 📁 Features/
│   │   │   ├── 📁 Auth/
│   │   │   │   ├── 📄 LoginCommand.cs
│   │   │   │   ├── 📄 LoginCommandHandler.cs
│   │   │   │   ├── 📄 RefreshTokenCommand.cs
│   │   │   │   └── 📄 LoginResponseDto.cs
│   │   │   │
│   │   │   ├── 📁 Properties/
│   │   │   │   ├── 📄 GetPropertiesQuery.cs
│   │   │   │   ├── 📄 GetPropertiesQueryHandler.cs
│   │   │   │   ├── 📄 UpdatePropertyStatusCommand.cs
│   │   │   │   ├── 📄 UpdatePropertyStatusHandler.cs
│   │   │   │   ├── 📄 PropertyDto.cs
│   │   │   │   └── 📄 PropertyStatisticsDto.cs
│   │   │   │
│   │   │   ├── 📁 Customers/
│   │   │   │   ├── 📄 CreateCustomerCommand.cs
│   │   │   │   ├── 📄 CreateCustomerHandler.cs
│   │   │   │   ├── 📄 GetCustomersQuery.cs
│   │   │   │   ├── 📄 LogActivityCommand.cs
│   │   │   │   └── 📄 CustomerDto.cs
│   │   │   │
│   │   │   ├── 📁 Transactions/
│   │   │   │   ├── 📄 CreateTransactionCommand.cs
│   │   │   │   ├── 📄 CreateTransactionHandler.cs
│   │   │   │   ├── 📄 ApproveTransactionCommand.cs
│   │   │   │   └── 📄 TransactionDto.cs
│   │   │   │
│   │   │   └── 📁 Reports/
│   │   │       ├── 📄 GetDashboardSummaryQuery.cs
│   │   │       ├── 📄 GetRevenueReportQuery.cs
│   │   │       └── 📄 DashboardSummaryDto.cs
│   │   │
│   │   ├── 📁 Interfaces/             # Contracts (không phụ thuộc Infrastructure)
│   │   │   ├── 📄 IAuthService.cs
│   │   │   ├── 📄 IPropertyRepository.cs
│   │   │   ├── 📄 ICustomerRepository.cs
│   │   │   ├── 📄 ITransactionRepository.cs
│   │   │   ├── 📄 ITokenService.cs
│   │   │   └── 📄 IEmailService.cs
│   │   │
│   │   └── 📁 Common/
│   │       ├── 📄 PagedResult.cs       # Generic pagination wrapper
│   │       ├── 📄 Result.cs            # Result<T> pattern
│   │       └── 📄 ValidationBehavior.cs # FluentValidation pipeline
│   │
│   ├── 📁 PhuongNamCRM.Domain         # ← Tầng miền (Entities, Rules)
│   │   │
│   │   ├── 📁 Entities/
│   │   │   ├── 📄 User.cs
│   │   │   ├── 📄 Role.cs
│   │   │   ├── 📄 Project.cs
│   │   │   ├── 📄 Subdivision.cs
│   │   │   ├── 📄 Property.cs
│   │   │   ├── 📄 PropertyStatusHistory.cs
│   │   │   ├── 📄 Customer.cs
│   │   │   ├── 📄 CustomerActivity.cs
│   │   │   ├── 📄 Transaction.cs
│   │   │   ├── 📄 PaymentSchedule.cs
│   │   │   ├── 📄 Commission.cs
│   │   │   ├── 📄 Campaign.cs
│   │   │   └── 📄 Lead.cs
│   │   │
│   │   ├── 📁 Enums/
│   │   │   ├── 📄 SaleStatus.cs       # Available, Reserved, Deposited, Sold...
│   │   │   ├── 📄 LeadStatus.cs
│   │   │   ├── 📄 ActivityType.cs
│   │   │   └── 📄 TransactionStatus.cs
│   │   │
│   │   └── 📁 ValueObjects/
│   │       ├── 📄 Money.cs            # Đảm bảo không âm
│   │       └── 📄 PhoneNumber.cs      # Validation SĐT VN
│   │
│   └── 📁 PhuongNamCRM.Infrastructure # ← Tầng hạ tầng (DB, Email, Security)
│       │
│       ├── 📁 Persistence/
│       │   ├── 📄 AppDbContext.cs               # EF Core DbContext
│       │   ├── 📄 AppDbContextFactory.cs        # Design-time factory
│       │   │
│       │   ├── 📁 Configurations/               # EF Fluent API configs
│       │   │   ├── 📄 PropertyConfiguration.cs
│       │   │   ├── 📄 CustomerConfiguration.cs
│       │   │   └── 📄 TransactionConfiguration.cs
│       │   │
│       │   ├── 📁 Repositories/
│       │   │   ├── 📄 PropertyRepository.cs
│       │   │   ├── 📄 CustomerRepository.cs
│       │   │   ├── 📄 TransactionRepository.cs
│       │   │   └── 📄 BaseRepository.cs
│       │   │
│       │   └── 📁 Migrations/                   # EF Migrations (auto-gen)
│       │
│       ├── 📁 Security/
│       │   ├── 📄 RsaTokenService.cs           # RSA-signed JWT
│       │   ├── 📄 PasswordHasher.cs            # BCrypt wrapper
│       │   └── 📄 EncryptionService.cs         # AES-256 cho dữ liệu nhạy cảm
│       │
│       └── 📁 Services/
│           ├── 📄 EmailService.cs              # MailKit/SMTP
│           └── 📄 LeadAutoAssignService.cs     # Round-robin auto-assign
│
├── 📁 tests/
│   ├── 📁 PhuongNamCRM.UnitTests/
│   │   ├── 📄 PropertyStatusTests.cs
│   │   └── 📄 CommissionCalculationTests.cs
│   └── 📁 PhuongNamCRM.IntegrationTests/
│       └── 📄 AuthEndpointTests.cs
│
└── 📁 docker/
    ├── 📄 sqlserver-init.sql           # Khởi tạo DB + seed data
    └── 📄 backup.sh                    # Script sao lưu DB tự động

```

---

## docker-compose.yml (Mẫu)

```yaml
version: '3.9'

services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    container_name: phuongnam_db
    environment:
      SA_PASSWORD: "${DB_PASSWORD}"
      ACCEPT_EULA: "Y"
    ports:
      - "1433:1433"
    volumes:
      - sqlserver_data:/var/opt/mssql
      - ./docker/sqlserver-init.sql:/docker-entrypoint-initdb.d/init.sql
    restart: always

  api:
    build:
      context: ./src/PhuongNamCRM.API
      dockerfile: Dockerfile
    container_name: phuongnam_api
    ports:
      - "8080:8080"
    environment:
      - ConnectionStrings__Default=Server=sqlserver;Database=PhuongNamCRM;User=sa;Password=${DB_PASSWORD}
      - Jwt__RsaPrivateKey=${RSA_PRIVATE_KEY}
      - Jwt__Issuer=phuongnam.vn
      - Jwt__ExpiryMinutes=60
    depends_on:
      - sqlserver
    restart: always

volumes:
  sqlserver_data:
```

---

## NuGet Packages Chính

| Package | Mục đích |
|---|---|
| `Microsoft.EntityFrameworkCore.SqlServer` | ORM |
| `MediatR` | CQRS Handler |
| `FluentValidation.AspNetCore` | Validation |
| `BCrypt.Net-Next` | Hash mật khẩu |
| `System.IdentityModel.Tokens.Jwt` | JWT (RSA) |
| `Swashbuckle.AspNetCore` | Swagger UI |
| `Serilog.AspNetCore` | Structured logging |
| `MailKit` | Gửi email |

---

## Luồng xử lý Request (Clean Architecture)

```
HTTP Request
    ↓
Controller (API Layer)
    ↓ MediatR.Send(Command/Query)
Application Handler
    ↓ IRepository interface
Infrastructure Repository
    ↓ EF Core
SQL Server Database
    ↑ Result<T>
Controller → HTTP Response
```
