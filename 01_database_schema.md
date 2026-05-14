# DATABASE SCHEMA — PHƯƠNG NAM CRM SYSTEM
## SQL Server — Chuẩn hóa 3NF, Hỗ trợ Giao dịch Bất động sản

---

## MODULE 1: PHÂN QUYỀN & NGƯỜI DÙNG

```sql
-- =============================================
-- BẢNG: Roles (Vai trò)
-- =============================================
CREATE TABLE Roles (
    RoleId      INT IDENTITY(1,1) PRIMARY KEY,
    RoleName    NVARCHAR(50) NOT NULL UNIQUE,   -- 'GiamDoc','QuanLy','Sales','Marketing'
    Description NVARCHAR(255),
    CreatedAt   DATETIME2 DEFAULT GETUTCDATE()
);

-- =============================================
-- BẢNG: Users (Người dùng)
-- =============================================
CREATE TABLE Users (
    UserId          INT IDENTITY(1,1) PRIMARY KEY,
    FullName        NVARCHAR(150) NOT NULL,
    Email           NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash    NVARCHAR(512) NOT NULL,       -- BCrypt hash
    PhoneNumber     NVARCHAR(20),
    AvatarUrl       NVARCHAR(500),
    RoleId          INT NOT NULL REFERENCES Roles(RoleId),
    IsActive        BIT DEFAULT 1,
    RefreshToken    NVARCHAR(512),
    TokenExpiry     DATETIME2,
    CreatedAt       DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt       DATETIME2 DEFAULT GETUTCDATE()
);
CREATE INDEX IX_Users_Email ON Users(Email);
CREATE INDEX IX_Users_RoleId ON Users(RoleId);
```

---

## MODULE 2: DỰ ÁN & GIỎ HÀNG (INVENTORY)

```sql
-- =============================================
-- BẢNG: Projects (Dự án)
-- =============================================
CREATE TABLE Projects (
    ProjectId       INT IDENTITY(1,1) PRIMARY KEY,
    ProjectCode     NVARCHAR(50) NOT NULL UNIQUE,   -- 'ECOCITY','LBV'
    ProjectName     NVARCHAR(200) NOT NULL,
    Location        NVARCHAR(500),
    TotalArea       DECIMAL(12,2),                 -- m2
    LegalStatus     NVARCHAR(100),                 -- 'Đã có sổ','Chờ pháp lý'
    StartDate       DATE,
    ExpectedEndDate DATE,
    IsActive        BIT DEFAULT 1,
    CreatedAt       DATETIME2 DEFAULT GETUTCDATE()
);

-- =============================================
-- BẢNG: Subdivisions (Phân khu — London, Paris...)
-- =============================================
CREATE TABLE Subdivisions (
    SubdivisionId   INT IDENTITY(1,1) PRIMARY KEY,
    ProjectId       INT NOT NULL REFERENCES Projects(ProjectId),
    SubdivisionCode NVARCHAR(50) NOT NULL,         -- 'LDN','PAR','GNV'
    SubdivisionName NVARCHAR(100) NOT NULL,        -- 'London','Paris','Geneva'
    TotalUnits      INT,
    Description     NVARCHAR(500),
    CreatedAt       DATETIME2 DEFAULT GETUTCDATE(),
    UNIQUE (ProjectId, SubdivisionCode)
);

-- =============================================
-- BẢNG: PropertyTypes (Loại BĐS)
-- =============================================
CREATE TABLE PropertyTypes (
    PropertyTypeId  INT IDENTITY(1,1) PRIMARY KEY,
    TypeCode        NVARCHAR(20) NOT NULL UNIQUE,  -- 'BT','NP','CH','LO'
    TypeName        NVARCHAR(100) NOT NULL          -- 'Biệt thự','Nhà phố'
);
INSERT INTO PropertyTypes VALUES ('BT','Biệt Thự'),('NP','Nhà Phố'),
                                  ('CH','Căn Hộ'),('LO','Lô Đất');

-- =============================================
-- BẢNG: ConstructionStatuses (Trạng thái thi công)
-- =============================================
CREATE TABLE ConstructionStatuses (
    StatusId    INT IDENTITY(1,1) PRIMARY KEY,
    StatusCode  NVARCHAR(50) NOT NULL UNIQUE,
    StatusName  NVARCHAR(150) NOT NULL
);
INSERT INTO ConstructionStatuses VALUES
    ('CHUA_THI_CONG', N'Chưa thi công'),
    ('DANG_THI_CONG', N'Đang thi công'),
    ('DA_CAT_NOC',    N'Đã cất nóc'),
    ('HOAN_THIEN',    N'Hoàn thiện'),
    ('DA_NGHIEM_THU', N'Đã nghiệm thu');

-- =============================================
-- BẢNG: Properties (Lô đất / Căn hộ — Giỏ hàng)
-- =============================================
CREATE TABLE Properties (
    PropertyId          INT IDENTITY(1,1) PRIMARY KEY,
    SubdivisionId       INT NOT NULL REFERENCES Subdivisions(SubdivisionId),
    PropertyTypeId      INT NOT NULL REFERENCES PropertyTypes(PropertyTypeId),
    ConstructionStatusId INT NOT NULL REFERENCES ConstructionStatuses(StatusId),

    -- Mã định danh
    TechnicalCode       NVARCHAR(50) NOT NULL,   -- Ký hiệu lô: 'GV3.1.2','LK5.2.5'
    CommercialCode      NVARCHAR(50),            -- Ký hiệu TM: 'L12','ML44'
    RoadName            NVARCHAR(150),           -- Tên đường

    -- Diện tích
    LandArea            DECIMAL(10,2),           -- m2 đất
    FloorArea           DECIMAL(10,2),           -- m2 sàn xây dựng
    Frontage            DECIMAL(8,2),            -- Chiều rộng mặt tiền (m)

    -- Giá
    PriceRumorMin       DECIMAL(18,0),           -- Giá Rumor MIN (VND)
    PriceRumorMax       DECIMAL(18,0),           -- Giá Rumor MAX (VND)
    OfficialPrice       DECIMAL(18,0),           -- Giá chuyển nhượng chính thức
    PricePerM2          AS (CASE WHEN LandArea > 0 THEN OfficialPrice / LandArea ELSE NULL END),

    -- Trạng thái bán hàng
    SaleStatus          NVARCHAR(30) NOT NULL DEFAULT 'AVAILABLE',
    -- CHECK: 'AVAILABLE','RESERVED','DEPOSITED','SOLD','LOCKED'

    -- Pháp lý & đặc điểm
    Direction           NVARCHAR(50),            -- Hướng: 'Đông','Tây Bắc'...
    LegalStatus         NVARCHAR(100),
    Notes               NVARCHAR(1000),
    IsActive            BIT DEFAULT 1,
    CreatedAt           DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt           DATETIME2 DEFAULT GETUTCDATE(),

    CONSTRAINT UQ_Property_TechCode UNIQUE (SubdivisionId, TechnicalCode)
);
CREATE INDEX IX_Properties_SaleStatus ON Properties(SaleStatus);
CREATE INDEX IX_Properties_SubdivisionId ON Properties(SubdivisionId);

-- =============================================
-- BẢNG: PropertyStatusHistory (Lịch sử trạng thái)
-- =============================================
CREATE TABLE PropertyStatusHistory (
    HistoryId       INT IDENTITY(1,1) PRIMARY KEY,
    PropertyId      INT NOT NULL REFERENCES Properties(PropertyId),
    ChangedByUserId INT NOT NULL REFERENCES Users(UserId),
    OldStatus       NVARCHAR(30),
    NewStatus       NVARCHAR(30) NOT NULL,
    Reason          NVARCHAR(500),
    ChangedAt       DATETIME2 DEFAULT GETUTCDATE()
);
```

---

## MODULE 3: KHÁCH HÀNG (CRM)

```sql
-- =============================================
-- BẢNG: LeadSources (Nguồn lead)
-- =============================================
CREATE TABLE LeadSources (
    SourceId    INT IDENTITY(1,1) PRIMARY KEY,
    SourceName  NVARCHAR(100) NOT NULL   -- 'Facebook','Zalo','Landing Page','Giới thiệu'
);

-- =============================================
-- BẢNG: Customers (Khách hàng)
-- =============================================
CREATE TABLE Customers (
    CustomerId      INT IDENTITY(1,1) PRIMARY KEY,
    FullName        NVARCHAR(150) NOT NULL,
    PhoneNumber     NVARCHAR(20) NOT NULL,
    Email           NVARCHAR(150),
    IdentityNumber  NVARCHAR(30),           -- CCCD/CMND (encrypted)
    DateOfBirth     DATE,
    Address         NVARCHAR(500),
    TaxCode         NVARCHAR(20),

    -- Phân loại CRM
    LeadStatus      NVARCHAR(30) DEFAULT 'NEW',
    -- CHECK: 'NEW','CONTACTED','INTERESTED','NEGOTIATING','DEPOSITED','CLOSED_WON','CLOSED_LOST'
    LeadSourceId    INT REFERENCES LeadSources(SourceId),
    AssignedSalesId INT REFERENCES Users(UserId),   -- Sales phụ trách
    Priority        TINYINT DEFAULT 2,              -- 1=Hot, 2=Warm, 3=Cold

    -- Sở thích
    BudgetMin       DECIMAL(18,0),
    BudgetMax       DECIMAL(18,0),
    InterestedAreas NVARCHAR(500),                  -- 'London,Paris'

    Notes           NVARCHAR(2000),
    IsActive        BIT DEFAULT 1,
    CreatedAt       DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt       DATETIME2 DEFAULT GETUTCDATE()
);
CREATE INDEX IX_Customers_AssignedSales ON Customers(AssignedSalesId);
CREATE INDEX IX_Customers_LeadStatus ON Customers(LeadStatus);
CREATE INDEX IX_Customers_Phone ON Customers(PhoneNumber);

-- =============================================
-- BẢNG: CustomerActivities (Lịch sử chăm sóc)
-- =============================================
CREATE TABLE CustomerActivities (
    ActivityId      INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId      INT NOT NULL REFERENCES Customers(CustomerId),
    SalesUserId     INT NOT NULL REFERENCES Users(UserId),
    ActivityType    NVARCHAR(30) NOT NULL,
    -- CHECK: 'CALL','MEETING','EMAIL','SITE_VISIT','FOLLOW_UP','NOTE'
    Subject         NVARCHAR(200),
    Description     NVARCHAR(2000),
    ScheduledAt     DATETIME2,
    CompletedAt     DATETIME2,
    Outcome         NVARCHAR(500),
    NextAction      NVARCHAR(500),
    CreatedAt       DATETIME2 DEFAULT GETUTCDATE()
);
```

---

## MODULE 4: GIAO DỊCH & HỢP ĐỒNG

```sql
-- =============================================
-- BẢNG: DiscountPolicies (Chính sách chiết khấu)
-- =============================================
CREATE TABLE DiscountPolicies (
    PolicyId        INT IDENTITY(1,1) PRIMARY KEY,
    PolicyName      NVARCHAR(200) NOT NULL,      -- 'Thanh toán sớm 90%','Mua sỉ 3 lô'
    DiscountType    NVARCHAR(20) NOT NULL,        -- 'PERCENT','FIXED'
    DiscountValue   DECIMAL(10,4) NOT NULL,       -- % hoặc số tiền cố định
    Condition       NVARCHAR(500),
    ValidFrom       DATE,
    ValidTo         DATE,
    IsActive        BIT DEFAULT 1
);

-- =============================================
-- BẢNG: Transactions (Giao dịch)
-- =============================================
CREATE TABLE Transactions (
    TransactionId   INT IDENTITY(1,1) PRIMARY KEY,
    PropertyId      INT NOT NULL REFERENCES Properties(PropertyId),
    CustomerId      INT NOT NULL REFERENCES Customers(CustomerId),
    SalesUserId     INT NOT NULL REFERENCES Users(UserId),

    -- Giá và chiết khấu
    AgreedPrice     DECIMAL(18,0) NOT NULL,
    DiscountPolicyId INT REFERENCES DiscountPolicies(PolicyId),
    DiscountAmount  DECIMAL(18,0) DEFAULT 0,
    FinalPrice      AS (AgreedPrice - DiscountAmount),

    -- Trạng thái
    Status          NVARCHAR(30) NOT NULL DEFAULT 'DRAFT',
    -- CHECK: 'DRAFT','PENDING_APPROVAL','APPROVED','DEPOSITED','CONTRACTED','COMPLETED','CANCELLED'
    ApprovedByUserId INT REFERENCES Users(UserId),
    ApprovedAt      DATETIME2,

    Notes           NVARCHAR(2000),
    ContractNumber  NVARCHAR(100),
    SignedAt        DATETIME2,
    CreatedAt       DATETIME2 DEFAULT GETUTCDATE(),
    UpdatedAt       DATETIME2 DEFAULT GETUTCDATE()
);

-- =============================================
-- BẢNG: PaymentSchedules (Đợt thanh toán)
-- =============================================
CREATE TABLE PaymentSchedules (
    ScheduleId      INT IDENTITY(1,1) PRIMARY KEY,
    TransactionId   INT NOT NULL REFERENCES Transactions(TransactionId),
    InstallmentNo   INT NOT NULL,               -- Đợt 1, 2, 3...
    Description     NVARCHAR(200),              -- 'Tiền cọc','Đợt 1 - 30%','Ngân hàng 70%'
    Percentage      DECIMAL(5,2),              -- % trên tổng giá
    Amount          DECIMAL(18,0) NOT NULL,
    DueDate         DATE NOT NULL,
    PaymentMethod   NVARCHAR(50),              -- 'CASH','TRANSFER','BANK_LOAN'
    PaidAmount      DECIMAL(18,0) DEFAULT 0,
    PaidAt          DATETIME2,
    Status          NVARCHAR(20) DEFAULT 'PENDING',
    -- CHECK: 'PENDING','PARTIALLY_PAID','PAID','OVERDUE'
    CreatedAt       DATETIME2 DEFAULT GETUTCDATE()
);

-- =============================================
-- BẢNG: CommissionRules (Quy tắc hoa hồng)
-- =============================================
CREATE TABLE CommissionRules (
    RuleId          INT IDENTITY(1,1) PRIMARY KEY,
    PropertyTypeId  INT REFERENCES PropertyTypes(PropertyTypeId),
    CommissionRate  DECIMAL(5,4) NOT NULL,      -- VD: 0.02 = 2%
    ValidFrom       DATE,
    ValidTo         DATE,
    IsActive        BIT DEFAULT 1
);

-- =============================================
-- BẢNG: Commissions (Hoa hồng)
-- =============================================
CREATE TABLE Commissions (
    CommissionId    INT IDENTITY(1,1) PRIMARY KEY,
    TransactionId   INT NOT NULL REFERENCES Transactions(TransactionId),
    SalesUserId     INT NOT NULL REFERENCES Users(UserId),
    CommissionRate  DECIMAL(5,4) NOT NULL,
    CommissionAmount DECIMAL(18,0) NOT NULL,
    Status          NVARCHAR(20) DEFAULT 'PENDING', -- 'PENDING','APPROVED','PAID'
    PaidAt          DATETIME2,
    CreatedAt       DATETIME2 DEFAULT GETUTCDATE()
);
```

---

## MODULE 5: MARKETING

```sql
-- =============================================
-- BẢNG: Campaigns (Chiến dịch Marketing)
-- =============================================
CREATE TABLE Campaigns (
    CampaignId      INT IDENTITY(1,1) PRIMARY KEY,
    CampaignName    NVARCHAR(200) NOT NULL,
    Channel         NVARCHAR(50),              -- 'Facebook','Google','Event','Zalo'
    Budget          DECIMAL(18,0),
    ActualSpend     DECIMAL(18,0) DEFAULT 0,
    StartDate       DATE,
    EndDate         DATE,
    TargetLeads     INT,
    ActualLeads     INT DEFAULT 0,
    Status          NVARCHAR(20) DEFAULT 'PLANNING',
    CreatedByUserId INT REFERENCES Users(UserId),
    ApprovedByUserId INT REFERENCES Users(UserId),
    CreatedAt       DATETIME2 DEFAULT GETUTCDATE()
);

-- =============================================
-- BẢNG: Leads (Từ Marketing — tự động phân bổ)
-- =============================================
CREATE TABLE Leads (
    LeadId          INT IDENTITY(1,1) PRIMARY KEY,
    CampaignId      INT REFERENCES Campaigns(CampaignId),
    FullName        NVARCHAR(150),
    PhoneNumber     NVARCHAR(20),
    Email           NVARCHAR(150),
    Message         NVARCHAR(1000),
    AssignedSalesId INT REFERENCES Users(UserId),   -- Auto-assign
    ConvertedCustomerId INT REFERENCES Customers(CustomerId),
    Status          NVARCHAR(20) DEFAULT 'NEW',     -- 'NEW','ASSIGNED','CONVERTED','DROPPED'
    SubmittedAt     DATETIME2 DEFAULT GETUTCDATE()
);
```

---

## INDEX & CONSTRAINTS TỔNG HỢP

```sql
-- Đảm bảo tính toàn vẹn: 1 lô chỉ có 1 giao dịch active
CREATE UNIQUE INDEX UQ_Active_Transaction
ON Transactions(PropertyId)
WHERE Status NOT IN ('CANCELLED');

-- Audit trigger UpdatedAt
CREATE TRIGGER trg_Properties_UpdatedAt
ON Properties AFTER UPDATE AS
    UPDATE Properties SET UpdatedAt = GETUTCDATE()
    WHERE PropertyId IN (SELECT PropertyId FROM inserted);

CREATE TRIGGER trg_Transactions_UpdatedAt
ON Transactions AFTER UPDATE AS
    UPDATE Transactions SET UpdatedAt = GETUTCDATE()
    WHERE TransactionId IN (SELECT TransactionId FROM inserted);
```
