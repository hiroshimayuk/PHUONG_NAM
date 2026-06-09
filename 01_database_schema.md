# DATABASE SCHEMA — PHƯƠNG NAM CRM
## SQL Server (MSI\SQLEXPRESS) — Database: PhuongNamCRM
## Trạng thái thực tế tính đến 29/05/2026

> Schema được quản lý bằng **EF Core 9 Migrations** (code-first).  
> Migrations đã apply: `InitialCreate`, `AddCampaignModule`

---

## Tài khoản & Phân quyền

```sql
-- =============================================
-- Roles — 4 vai trò hệ thống
-- =============================================
CREATE TABLE Roles (
    RoleId      INT IDENTITY(1,1) PRIMARY KEY,
    RoleName    NVARCHAR(50)  NOT NULL UNIQUE,  -- 'GiamDoc','QuanLy','Sales','Marketing'
    Description NVARCHAR(255),
    CreatedAt   DATETIME2     DEFAULT GETUTCDATE()
);
-- Seeded: GiamDoc | QuanLy | Sales | Marketing

-- =============================================
-- Users — Người dùng hệ thống
-- =============================================
CREATE TABLE Users (
    UserId          INT           IDENTITY(1,1) PRIMARY KEY,
    FullName        NVARCHAR(150) NOT NULL,
    Email           NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash    NVARCHAR(512) NOT NULL,   -- BCrypt.Net-Next 4.0.3
    PhoneNumber     NVARCHAR(20),
    AvatarUrl       NVARCHAR(500),
    RoleId          INT           NOT NULL REFERENCES Roles(RoleId),
    IsActive        BIT           DEFAULT 1,
    RefreshToken    NVARCHAR(512),            -- HMAC-SHA256 JWT refresh token
    TokenExpiry     DATETIME2,
    CreatedAt       DATETIME2     DEFAULT GETUTCDATE(),
    UpdatedAt       DATETIME2     DEFAULT GETUTCDATE()
);
CREATE INDEX IX_Users_Email  ON Users(Email);
CREATE INDEX IX_Users_RoleId ON Users(RoleId);
-- Seeded: giamdoc@phuongnam.vn | quanly@phuongnam.vn | sales@phuongnam.vn (Admin@2025)
```

---

## Dự án & Giỏ hàng (Inventory)

```sql
-- =============================================
-- Projects — Dự án bất động sản
-- =============================================
CREATE TABLE Projects (
    ProjectId       INT           IDENTITY(1,1) PRIMARY KEY,
    ProjectCode     NVARCHAR(50)  NOT NULL UNIQUE,  -- 'ECO01'
    ProjectName     NVARCHAR(200) NOT NULL,          -- 'Ecocity Premia'
    Location        NVARCHAR(500),                   -- 'Bình Chánh, TP.HCM'
    TotalArea       DECIMAL(12,2),                   -- hecta
    LegalStatus     NVARCHAR(100),                   -- 'Đã có 1/500'
    StartDate       DATE,
    IsActive        BIT           DEFAULT 1,
    CreatedAt       DATETIME2     DEFAULT GETUTCDATE()
);
-- Seeded: ECO01 — Ecocity Premia, Bình Chánh, 150ha

-- =============================================
-- Subdivisions — Phân khu
-- =============================================
CREATE TABLE Subdivisions (
    SubdivisionId   INT           IDENTITY(1,1) PRIMARY KEY,
    ProjectId       INT           NOT NULL REFERENCES Projects(ProjectId),
    SubdivisionCode NVARCHAR(50)  NOT NULL,  -- 'LDN','PAR','GNV','MI','MA'
    SubdivisionName NVARCHAR(100) NOT NULL,  -- 'London','Paris','Geneva','Milano','Madrid'
    TotalUnits      INT,
    Description     NVARCHAR(500),
    CreatedAt       DATETIME2     DEFAULT GETUTCDATE(),
    UNIQUE (ProjectId, SubdivisionCode)
);
-- Seeded: LDN(80) | PAR(60) | GNV(45) | MI(70) | MA(55) lô

-- =============================================
-- PropertyTypes — Loại bất động sản
-- =============================================
CREATE TABLE PropertyTypes (
    PropertyTypeId  INT           IDENTITY(1,1) PRIMARY KEY,
    TypeCode        NVARCHAR(20)  NOT NULL UNIQUE,  -- 'BT','NP','CH','LO'
    TypeName        NVARCHAR(100) NOT NULL           -- 'Biệt Thự','Nhà Phố','Căn Hộ','Lô Đất'
);

-- =============================================
-- ConstructionStatuses — Tiến độ thi công
-- =============================================
CREATE TABLE ConstructionStatuses (
    StatusId    INT           IDENTITY(1,1) PRIMARY KEY,
    StatusCode  NVARCHAR(50)  NOT NULL UNIQUE,
    StatusName  NVARCHAR(150) NOT NULL
);
-- Seeded: CHUA_THI_CONG | DANG_THI_CONG | DA_CAT_NOC | HOAN_THIEN | DA_NGHIEM_THU

-- =============================================
-- Properties — Lô đất / Căn hộ (Giỏ hàng)
-- SaleStatus là int ENUM (EF Core)
-- =============================================
CREATE TABLE Properties (
    PropertyId            INT           IDENTITY(1,1) PRIMARY KEY,
    SubdivisionId         INT           NOT NULL REFERENCES Subdivisions(SubdivisionId),
    PropertyTypeId        INT           NOT NULL REFERENCES PropertyTypes(PropertyTypeId),
    ConstructionStatusId  INT           NOT NULL REFERENCES ConstructionStatuses(StatusId),

    TechnicalCode         NVARCHAR(50)  NOT NULL,  -- 'LDN-BT-01','PAR-NP-01'
    CommercialCode        NVARCHAR(50),             -- 'L01','P01','GV01'
    RoadName              NVARCHAR(150),

    LandArea              DECIMAL(10,2),            -- m² đất
    FloorArea             DECIMAL(10,2),            -- m² sàn (căn hộ)
    Frontage              DECIMAL(8,2),             -- chiều rộng mặt tiền (m)

    -- Giá (VND)
    PriceRumorMin         DECIMAL(18,0),
    PriceRumorMax         DECIMAL(18,0),
    OfficialPrice         DECIMAL(18,0),

    SaleStatus            INT           NOT NULL DEFAULT 0,
    -- C# Enum: Available=0, Reserved=1, Deposited=2, Sold=3, Locked=4

    Direction             NVARCHAR(50),
    LegalStatus           NVARCHAR(100),
    Notes                 NVARCHAR(1000),
    IsActive              BIT           DEFAULT 1,
    CreatedAt             DATETIME2     DEFAULT GETUTCDATE(),
    UpdatedAt             DATETIME2     DEFAULT GETUTCDATE(),

    CONSTRAINT UQ_Property_TechCode UNIQUE (SubdivisionId, TechnicalCode)
);
CREATE INDEX IX_Properties_SaleStatus    ON Properties(SaleStatus);
CREATE INDEX IX_Properties_Subdivision   ON Properties(SubdivisionId);
CREATE INDEX IX_Properties_Type          ON Properties(PropertyTypeId);
-- Seeded: 50 lô (London:12 | Paris:10 | Geneva:8 | Milano:10 | Madrid:10)

-- =============================================
-- PropertyStatusHistories — Lịch sử trạng thái lô
-- =============================================
CREATE TABLE PropertyStatusHistories (
    HistoryId       INT           IDENTITY(1,1) PRIMARY KEY,
    PropertyId      INT           NOT NULL REFERENCES Properties(PropertyId),
    ChangedByUserId INT           NOT NULL REFERENCES Users(UserId),
    OldStatus       INT,
    NewStatus       INT           NOT NULL,
    Reason          NVARCHAR(500),
    ChangedAt       DATETIME2     DEFAULT GETUTCDATE()
);
```

---

## Khách hàng (CRM)

```sql
-- =============================================
-- LeadSources — Nguồn lead
-- =============================================
CREATE TABLE LeadSources (
    SourceId    INT           IDENTITY(1,1) PRIMARY KEY,
    SourceName  NVARCHAR(100) NOT NULL
);
-- Seeded: Facebook | Zalo OA | Landing Page | Giới thiệu | Event / Hội chợ

-- =============================================
-- Customers — Khách hàng
-- LeadStatus & Priority là int ENUM
-- IdentityNumber (CCCD) được mã hóa AES-256-GCM trước khi lưu DB
-- =============================================
CREATE TABLE Customers (
    CustomerId      INT           IDENTITY(1,1) PRIMARY KEY,
    FullName        NVARCHAR(150) NOT NULL,
    PhoneNumber     NVARCHAR(20)  NOT NULL,
    Email           NVARCHAR(150),
    IdentityNumber  NVARCHAR(512),  -- CCCD/CMND — mã hóa AES-256-GCM, format: "ENC:v1:{base64}"
    DateOfBirth     DATE,
    Address         NVARCHAR(500),
    TaxCode         NVARCHAR(20),

    LeadStatus      INT           DEFAULT 0,
    -- C# Enum: New=0,Contacted=1,Interested=2,Negotiating=3,Deposited=4,ClosedWon=5,ClosedLost=6
    LeadSourceId    INT           REFERENCES LeadSources(SourceId),
    AssignedSalesId INT           REFERENCES Users(UserId),
    Priority        INT           DEFAULT 2,  -- C# Enum: Hot=1,Warm=2,Cold=3

    BudgetMin       DECIMAL(18,0),
    BudgetMax       DECIMAL(18,0),
    InterestedAreas NVARCHAR(500),            -- 'London,Paris'

    Notes           NVARCHAR(2000),
    IsActive        BIT           DEFAULT 1,
    CreatedAt       DATETIME2     DEFAULT GETUTCDATE(),
    UpdatedAt       DATETIME2     DEFAULT GETUTCDATE()
);
CREATE INDEX IX_Customers_AssignedSales ON Customers(AssignedSalesId);
CREATE INDEX IX_Customers_LeadStatus   ON Customers(LeadStatus);
CREATE INDEX IX_Customers_Phone        ON Customers(PhoneNumber);
-- Seeded: 8 khách hàng với các LeadStatus và Priority khác nhau

-- =============================================
-- CustomerActivities — Nhật ký chăm sóc
-- ActivityType là int ENUM
-- =============================================
CREATE TABLE CustomerActivities (
    ActivityId      INT           IDENTITY(1,1) PRIMARY KEY,
    CustomerId      INT           NOT NULL REFERENCES Customers(CustomerId),
    SalesUserId     INT           NOT NULL REFERENCES Users(UserId),
    ActivityType    INT           NOT NULL,
    -- C# Enum: Call=0,Meeting=1,Email=2,SiteVisit=3,FollowUp=4,Note=5
    Subject         NVARCHAR(200),
    Description     NVARCHAR(2000),
    ScheduledAt     DATETIME2,
    CompletedAt     DATETIME2,
    Outcome         NVARCHAR(500),
    NextAction      NVARCHAR(500),
    CreatedAt       DATETIME2     DEFAULT GETUTCDATE()
);
```

---

## Giao dịch & Hoa hồng

```sql
-- =============================================
-- DiscountPolicies — Chính sách chiết khấu
-- =============================================
CREATE TABLE DiscountPolicies (
    PolicyId        INT           IDENTITY(1,1) PRIMARY KEY,
    PolicyName      NVARCHAR(200) NOT NULL,
    DiscountType    NVARCHAR(20)  NOT NULL,  -- 'PERCENT' | 'FIXED'
    DiscountValue   DECIMAL(10,4) NOT NULL,
    Condition       NVARCHAR(500),
    ValidFrom       DATE,
    ValidTo         DATE,
    IsActive        BIT           DEFAULT 1
);

-- =============================================
-- Transactions — Giao dịch
-- Status là int ENUM. FinalPrice computed trong app.
-- =============================================
CREATE TABLE Transactions (
    TransactionId    INT           IDENTITY(1,1) PRIMARY KEY,
    PropertyId       INT           NOT NULL REFERENCES Properties(PropertyId),
    CustomerId       INT           NOT NULL REFERENCES Customers(CustomerId),
    SalesUserId      INT           NOT NULL REFERENCES Users(UserId),

    AgreedPrice      DECIMAL(18,0) NOT NULL,
    DiscountPolicyId INT           REFERENCES DiscountPolicies(PolicyId),
    DiscountAmount   DECIMAL(18,0) DEFAULT 0,
    -- FinalPrice = AgreedPrice - DiscountAmount (computed trong C#)

    Status           INT           NOT NULL DEFAULT 0,
    -- C# Enum: Draft=0,PendingApproval=1,Approved=2,Deposited=3,Contracted=4,Completed=5,Cancelled=6
    ApprovedByUserId INT           REFERENCES Users(UserId),
    ApprovedAt       DATETIME2,

    Notes            NVARCHAR(2000),
    ContractNumber   NVARCHAR(100),
    SignedAt         DATETIME2,
    CreatedAt        DATETIME2     DEFAULT GETUTCDATE(),
    UpdatedAt        DATETIME2     DEFAULT GETUTCDATE()
);

-- =============================================
-- PaymentSchedules — Lịch thanh toán
-- =============================================
CREATE TABLE PaymentSchedules (
    ScheduleId      INT           IDENTITY(1,1) PRIMARY KEY,
    TransactionId   INT           NOT NULL REFERENCES Transactions(TransactionId),
    InstallmentNo   INT           NOT NULL,
    Description     NVARCHAR(200),
    Percentage      DECIMAL(5,2),
    Amount          DECIMAL(18,0) NOT NULL,
    DueDate         DATE          NOT NULL,
    PaymentMethod   NVARCHAR(50)  DEFAULT 'TRANSFER',  -- 'CASH','TRANSFER','BANK_LOAN'
    PaidAmount      DECIMAL(18,0) DEFAULT 0,
    PaidAt          DATETIME2,
    Status          NVARCHAR(20)  DEFAULT 'PENDING',   -- 'PENDING','PARTIALLY_PAID','PAID','OVERDUE'
    CreatedAt       DATETIME2     DEFAULT GETUTCDATE()
);

-- =============================================
-- Commissions — Hoa hồng Sales
-- Auto-created khi tạo Transaction (rate mặc định 2%)
-- =============================================
CREATE TABLE Commissions (
    CommissionId    INT           IDENTITY(1,1) PRIMARY KEY,
    TransactionId   INT           NOT NULL UNIQUE REFERENCES Transactions(TransactionId),
    SalesUserId     INT           NOT NULL REFERENCES Users(UserId),
    CommissionRate  DECIMAL(5,4)  NOT NULL DEFAULT 0.02,  -- 2%
    CommissionAmount DECIMAL(18,0) NOT NULL,               -- AgreedPrice × Rate
    Status          NVARCHAR(20)  DEFAULT 'PENDING',       -- 'PENDING','PAID','HOLD'
    PaidAt          DATETIME2,
    CreatedAt       DATETIME2     DEFAULT GETUTCDATE()
);
```

---

## Marketing (Campaigns — ✅ Đã implement đầy đủ)

```sql
-- =============================================
-- Campaigns — Chiến dịch marketing
-- Status là C# Enum: Planning=0,Active=1,Paused=2,Ended=3,Cancelled=4
-- Migration: AddCampaignModule (đã apply)
-- =============================================
CREATE TABLE Campaigns (
    CampaignId      INT           IDENTITY(1,1) PRIMARY KEY,
    Name            NVARCHAR(200) NOT NULL,
    Description     NVARCHAR(1000),
    Channel         NVARCHAR(100) NOT NULL,  -- 'Facebook Ads','Google Ads','Zalo OA','Email','Giới thiệu'
    Budget          DECIMAL(18,0) NOT NULL DEFAULT 0,
    Spent           DECIMAL(18,0) NOT NULL DEFAULT 0,
    Status          INT           NOT NULL DEFAULT 0,
    -- C# Enum: Planning=0, Active=1, Paused=2, Ended=3, Cancelled=4
    StartDate       DATE          NOT NULL,
    EndDate         DATE,
    CreatedByUserId INT           NOT NULL REFERENCES Users(UserId),
    CreatedAt       DATETIME2     DEFAULT GETUTCDATE(),
    UpdatedAt       DATETIME2     DEFAULT GETUTCDATE()
);
CREATE INDEX IX_Campaigns_Status ON Campaigns(Status);
CREATE INDEX IX_Campaigns_CreatedBy ON Campaigns(CreatedByUserId);
-- Seeded: 5 chiến dịch mẫu (POST /dev/seed-campaigns)

-- =============================================
-- CampaignLeads — Khách hàng tham gia chiến dịch
-- Bảng junction giữa Campaigns và Customers
-- =============================================
CREATE TABLE CampaignLeads (
    CampaignId  INT       NOT NULL REFERENCES Campaigns(CampaignId) ON DELETE CASCADE,
    CustomerId  INT       NOT NULL REFERENCES Customers(CustomerId),
    AddedAt     DATETIME2 DEFAULT GETUTCDATE(),
    Note        NVARCHAR(500),
    PRIMARY KEY (CampaignId, CustomerId)
);
```

---

## Enum Reference (C# ↔ DB)

| Enum | Values |
|---|---|
| `SaleStatus` | Available=0, Reserved=1, Deposited=2, Sold=3, Locked=4 |
| `TransactionStatus` | Draft=0, PendingApproval=1, Approved=2, Deposited=3, Contracted=4, Completed=5, Cancelled=6 |
| `LeadStatus` | New=0, Contacted=1, Interested=2, Negotiating=3, Deposited=4, ClosedWon=5, ClosedLost=6 |
| `ActivityType` | Call=0, Meeting=1, Email=2, SiteVisit=3, FollowUp=4, Note=5 |
| `CustomerPriority` | Hot=1, Warm=2, Cold=3 |
| `CampaignStatus` | Planning=0, Active=1, Paused=2, Ended=3, Cancelled=4 |

---

## Bảo mật — CCCD Encryption

| Trường | Bảng | Phương thức | Format lưu DB |
|---|---|---|---|
| `IdentityNumber` | `Customers` | AES-256-GCM | `ENC:v1:{base64(nonce+ciphertext+tag)}` |

- **Key:** 256-bit, cấu hình tại `Encryption:Key` trong `appsettings.json`
- **Nonce:** 12 bytes ngẫu nhiên mỗi lần encrypt → cùng plaintext cho ciphertext khác nhau
- **Auth Tag:** 16 bytes GCM — phát hiện tampered data
- **Policy:** List view trả về `***ENCRYPTED***`, Detail view giải mã (chỉ user có quyền)

---

## Dữ liệu mẫu hiện có

| Bảng | Số bản ghi | Ghi chú |
|---|---|---|
| Projects | 1 | Ecocity Premia (ECO01) |
| Subdivisions | 5 | London, Paris, Geneva, Milano, Madrid |
| Properties | 50 | Mix Available/Reserved/Deposited/Sold — giá 1.8–15 tỷ |
| Customers | 8 | Các LeadStatus/Priority khác nhau |
| Campaigns | 5 | Facebook Ads, Zalo OA, Email, Referral, Google Ads |
| CampaignLeads | 0 | Thêm thủ công qua API |
| Commissions | 0 | Tạo tự động khi có Transaction |
| Transactions | 0 | |

> **Seed main:** `POST http://localhost:8080/api/v1/dev/seed` (idempotent)  
> **Seed campaigns:** `POST http://localhost:8080/api/v1/dev/seed-campaigns` (idempotent)
