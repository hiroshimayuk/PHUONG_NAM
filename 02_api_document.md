# API DOCUMENT — PHƯƠNG NAM CRM
## RESTful API — C# .NET 9 | Base URL: `http://localhost:8080/api/v1`
## Trạng thái thực tế tính đến 21/05/2026

> **Auth:** JWT Bearer (HMAC-SHA256)  
> **Response format:** `{ success, message?, data?, timestamp }`  
> **✅ = Implemented & tested | ⚠️ = Partial | ❌ = Chưa implement**

---

## Tổng quan Endpoints

| # | Method | Endpoint | Roles | Status |
|---|---|---|---|---|
| | **AUTH** | | | |
| 1 | POST | `/auth/login` | ❌ Public | ✅ |
| 2 | POST | `/auth/refresh-token` | ❌ Public | ✅ |
| 3 | POST | `/auth/logout` | ✅ Any | ✅ |
| 4 | GET | `/auth/me` | ✅ Any | ✅ |
| | **PROPERTIES** | | | |
| 5 | GET | `/properties` | ✅ Any | ✅ |
| 6 | GET | `/properties/{id}` | ✅ Any | ✅ |
| 7 | PATCH | `/properties/{id}/status` | QuanLy, GiamDoc | ✅ |
| 8 | PUT | `/properties/{id}` | QuanLy, GiamDoc | ✅ |
| 9 | GET | `/properties/statistics` | ✅ Any | ✅ |
| | **CUSTOMERS** | | | |
| 10 | GET | `/customers` | ✅ Any | ✅ |
| 11 | GET | `/customers/{id}` | ✅ Any | ✅ |
| 12 | POST | `/customers` | ✅ Any | ✅ |
| 13 | PUT | `/customers/{id}` | ✅ Any | ✅ |
| 14 | POST | `/customers/{id}/activities` | ✅ Any | ✅ |
| | **TRANSACTIONS** | | | |
| 15 | GET | `/transactions` | ✅ Any | ✅ |
| 16 | GET | `/transactions/{id}` | ✅ Any | ✅ |
| 17 | POST | `/transactions` | ✅ Any | ✅ |
| 18 | PATCH | `/transactions/{id}/status` | QuanLy, GiamDoc | ✅ |
| | **PROJECTS** | | | |
| 19 | GET | `/projects` | ✅ Any | ✅ |
| 20 | GET | `/projects/{id}` | ✅ Any | ✅ |
| 21 | POST | `/projects` | QuanLy, GiamDoc | ✅ |
| 22 | POST | `/projects/{id}/subdivisions` | QuanLy, GiamDoc | ✅ |
| | **COMMISSIONS** | | | |
| 23 | GET | `/commissions` | ✅ Any | ✅ |
| | **DEV** | | | |
| 24 | POST | `/dev/seed` | ❌ Public (Dev only) | ✅ |

---

## 1. Authentication

### POST `/auth/login`

**Request:**
```json
{
  "email": "giamdoc@phuongnam.vn",
  "password": "Admin@2025"
}
```

**Response 200:**
```json
{
  "success": true,
  "data": {
    "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "refreshToken": "base64-random-string...",
    "expiresIn": 3600,
    "user": {
      "userId": 1,
      "fullName": "Nguyễn Văn Giám Đốc",
      "email": "giamdoc@phuongnam.vn",
      "role": "GiamDoc",
      "avatarUrl": null
    }
  }
}
```

**Response 401:**
```json
{ "success": false, "message": "Email hoặc mật khẩu không đúng." }
```

---

### POST `/auth/refresh-token`

**Request:** `{ "refreshToken": "..." }`  
**Response 200:** `{ "success": true, "data": { "accessToken": "...", "expiresIn": 3600 } }`

---

### POST `/auth/logout`
`Authorization: Bearer {token}`  
**Response:** `{ "success": true, "message": "Đăng xuất thành công." }`

---

### GET `/auth/me`
`Authorization: Bearer {token}`

**Response 200:**
```json
{
  "success": true,
  "data": {
    "userId": 1,
    "fullName": "Nguyễn Văn Giám Đốc",
    "email": "giamdoc@phuongnam.vn",
    "role": "GiamDoc",
    "phoneNumber": null
  }
}
```

---

## 2. Properties (Giỏ hàng)

### GET `/properties`

**Query parameters:**

| Tham số | Kiểu | Mô tả |
|---|---|---|
| `projectId` | int | Lọc theo dự án |
| `subdivisionId` | int | Lọc theo phân khu |
| `saleStatus` | string | `Available`, `Reserved`, `Deposited`, `Sold`, `Locked` |
| `propertyTypeId` | int | 1=BT, 2=NP, 3=CH, 4=LO |
| `minPrice` | decimal | Giá tối thiểu (VND) |
| `maxPrice` | decimal | Giá tối đa (VND) |
| `page` | int | Trang (default: 1) |
| `pageSize` | int | Số bản ghi (default: 20) |
| `sortBy` | string | `propertyId`, `price`, `area` |
| `sortDir` | string | `asc`, `desc` |

**Response 200:**
```json
{
  "success": true,
  "data": {
    "items": [
      {
        "propertyId": 1,
        "technicalCode": "LDN-BT-01",
        "commercialCode": "L01",
        "subdivisionName": "London",
        "projectName": "Ecocity Premia",
        "propertyType": "Biệt Thự",
        "landArea": 220.0,
        "floorArea": null,
        "frontage": null,
        "direction": "Đông Nam",
        "officialPrice": 8500000000,
        "pricePerM2": 38636363,
        "priceRumorMin": 7650000000,
        "priceRumorMax": 9350000000,
        "saleStatus": "Available",
        "constructionStatus": "Hoàn thiện",
        "legalStatus": null,
        "notes": null
      }
    ],
    "totalCount": 50,
    "page": 1,
    "pageSize": 20,
    "totalPages": 3
  }
}
```

---

### GET `/properties/{id}`

**Response 200:** Tương tự trên + `statusHistory[]`

```json
{
  "success": true,
  "data": {
    "propertyId": 1,
    "technicalCode": "LDN-BT-01",
    ...
    "statusHistory": [
      {
        "oldStatus": "Available",
        "newStatus": "Reserved",
        "changedBy": "Nguyễn Văn Sales",
        "reason": "Khách đặt chỗ",
        "changedAt": "2026-05-21T10:30:00Z"
      }
    ]
  }
}
```

---

### PATCH `/properties/{id}/status`
`Roles: QuanLy, GiamDoc`

**Request:**
```json
{
  "newStatus": "Reserved",
  "reason": "Khách hàng Trần Văn An đặt chỗ"
}
```

**SaleStatus flow:**
```
Available → Reserved → Deposited → Sold
Available → Locked
Any (trừ Sold) → Available  [khi hủy]
```

**Response 200:** `{ "success": true, "message": "Cập nhật trạng thái thành công." }`

---

### PUT `/properties/{id}`
`Roles: QuanLy, GiamDoc`

**Request:**
```json
{
  "officialPrice": 9000000000,
  "priceRumorMin": 8500000000,
  "priceRumorMax": 9500000000,
  "constructionStatusId": 4,
  "notes": "Cập nhật tiến độ tháng 5/2026"
}
```

---

### GET `/properties/statistics`

**Response 200:**
```json
{
  "success": true,
  "data": [
    {
      "subdivisionId": 1,
      "subdivisionName": "London",
      "total": 12,
      "available": 7,
      "reserved": 2,
      "deposited": 1,
      "sold": 2,
      "totalRevenue": 20000000000
    },
    {
      "subdivisionId": 2,
      "subdivisionName": "Paris",
      "total": 10,
      ...
    }
  ]
}
```

---

## 3. Customers (Khách hàng & Leads)

### GET `/customers`

**Query parameters:** `leadStatus`, `assignedSalesId`, `search`, `page`, `pageSize`

**Response 200:**
```json
{
  "success": true,
  "data": {
    "items": [
      {
        "customerId": 1,
        "fullName": "Trần Văn An",
        "phoneNumber": "0901111001",
        "email": "tranvan.an@gmail.com",
        "leadStatus": "Negotiating",
        "priority": "Hot",
        "assignedSalesName": "Nguyễn Văn Sales",
        "interestedAreas": "London",
        "createdAt": "2026-05-21T09:23:19Z"
      }
    ],
    "totalCount": 8,
    "page": 1,
    "pageSize": 20,
    "totalPages": 1
  }
}
```

---

### POST `/customers`

**Request:**
```json
{
  "fullName": "Phạm Thị Lan",
  "phoneNumber": "0912345678",
  "email": "phamthilan@gmail.com",
  "leadSourceId": 1,
  "budgetMin": 5000000000,
  "budgetMax": 9000000000,
  "interestedAreas": "London,Paris",
  "priority": 1,
  "assignedSalesId": 3
}
```

**Response 201:** `{ "success": true, "message": "Tạo khách hàng thành công.", "data": 9 }`

---

### POST `/customers/{id}/activities`

**Request:**
```json
{
  "activityType": "Call",
  "subject": "Tư vấn lô London L01",
  "description": "Khách quan tâm, muốn xem thực địa cuối tuần",
  "scheduledAt": "2026-05-25T09:00:00Z",
  "nextAction": "Sắp xếp đi xem đất"
}
```

**ActivityType values:** `Call`, `Meeting`, `Email`, `SiteVisit`, `FollowUp`, `Note`

---

## 4. Transactions (Giao dịch)

### GET `/transactions`

**Query parameters:** `customerId`, `propertyId`, `salesUserId`, `status`, `page`, `pageSize`

**Status values:** `Draft`, `PendingApproval`, `Approved`, `Deposited`, `Contracted`, `Completed`, `Cancelled`

**Response 200:**
```json
{
  "success": true,
  "data": {
    "items": [
      {
        "transactionId": 1,
        "propertyCode": "LDN-BT-01",
        "propertyCommercialCode": "L01",
        "subdivisionName": "London",
        "customerName": "Trần Văn An",
        "customerPhone": "0901111001",
        "salesName": "Nguyễn Văn Sales",
        "agreedPrice": 8500000000,
        "discountAmount": 0,
        "finalPrice": 8500000000,
        "status": "PendingApproval",
        "contractNumber": null,
        "createdAt": "2026-05-21T10:00:00Z",
        "approvedAt": null
      }
    ],
    "totalCount": 1,
    "page": 1,
    "pageSize": 15,
    "totalPages": 1
  }
}
```

---

### POST `/transactions`

> ⚡ Khi tạo giao dịch, system tự động:
> - Đổi `Property.SaleStatus` → `Deposited`
> - Tạo `Commission` record với rate 2%

**Request:**
```json
{
  "propertyId": 1,
  "customerId": 1,
  "agreedPrice": 8500000000,
  "discountPolicyId": null,
  "paymentSchedules": [
    {
      "installmentNo": 1,
      "description": "Tiền đặt cọc",
      "amount": 100000000,
      "dueDate": "2026-05-21",
      "paymentMethod": "TRANSFER"
    },
    {
      "installmentNo": 2,
      "description": "Đợt 1 (30%)",
      "percentage": 30,
      "amount": 2550000000,
      "dueDate": "2026-06-21",
      "paymentMethod": "TRANSFER"
    },
    {
      "installmentNo": 3,
      "description": "Ngân hàng (70%)",
      "percentage": 70,
      "amount": 5950000000,
      "dueDate": "2026-08-21",
      "paymentMethod": "BANK_LOAN"
    }
  ]
}
```

**Response 201:** `{ "success": true, "message": "Tạo giao dịch thành công.", "data": 1 }`

**Response 400 (lô không Available):**
```json
{
  "success": false,
  "message": "Lô đang ở trạng thái 'Deposited', không thể tạo giao dịch."
}
```

---

### PATCH `/transactions/{id}/status`
`Roles: QuanLy, GiamDoc`

> ⚡ Business logic tự động:
> - `Completed` → Property.SaleStatus = `Sold`
> - `Cancelled` → Property.SaleStatus = `Available`

**Request:**
```json
{ "decision": "Approved", "note": "Chiết khấu hợp lệ" }
```

**Decision values:** `PendingApproval`, `Approved`, `Cancelled`, `Completed`

**Status Flow:**
```
Draft → PendingApproval → Approved → Completed
                       ↘ Cancelled
```

---

## 5. Projects (Dự án)

### GET `/projects`

**Response 200:**
```json
{
  "success": true,
  "data": [
    {
      "projectId": 1,
      "projectCode": "ECO01",
      "projectName": "Ecocity Premia",
      "location": "Bình Chánh, TP.HCM",
      "isActive": true,
      "subdivisionCount": 5,
      "totalUnits": 310,
      "createdAt": "2026-05-21T09:23:18Z"
    }
  ]
}
```

---

### GET `/projects/{id}`

**Response 200:** Chi tiết dự án + mảng `subdivisions[]`

---

### POST `/projects`
`Roles: QuanLy, GiamDoc`

**Request:**
```json
{
  "projectCode": "LBV01",
  "projectName": "Long Biên Villas",
  "location": "Long An, Việt Nam",
  "totalArea": 200,
  "legalStatus": "Đang hoàn thiện 1/500",
  "startDate": "2026-06-01"
}
```

---

### POST `/projects/{id}/subdivisions`
`Roles: QuanLy, GiamDoc`

**Request:**
```json
{
  "projectId": 2,
  "subdivisionCode": "ROM",
  "subdivisionName": "Roma",
  "totalUnits": 90,
  "description": "Biệt thự liên kế mặt hồ"
}
```

---

## 6. Commissions (Hoa hồng)

### GET `/commissions?page=1&pageSize=20`

**Response 200:**
```json
{
  "success": true,
  "data": {
    "items": [
      {
        "commissionId": 1,
        "transactionId": 1,
        "salesName": "Nguyễn Văn Sales",
        "propertyCode": "LDN-BT-01",
        "subdivisionName": "London",
        "customerName": "Trần Văn An",
        "agreedPrice": 8500000000,
        "commissionRate": 0.02,
        "commissionAmount": 170000000,
        "status": "PENDING",
        "paidAt": null,
        "createdAt": "2026-05-21T10:00:00Z"
      }
    ],
    "totalCount": 1,
    "page": 1,
    "pageSize": 20,
    "totalPages": 1
  }
}
```

---

## 7. Dev (Development Only)

### POST `/dev/seed`
> ⚠️ Chỉ hoạt động trong môi trường `Development`. Idempotent (không seed nếu đã có Project).

**Response 200 (lần đầu):**
```json
{
  "message": "Seed thành công!",
  "project": "Ecocity Premia",
  "subdivisions": 5,
  "properties": 50,
  "customers": 8
}
```

**Response 200 (đã có data):**
```json
{ "message": "Dữ liệu đã tồn tại, bỏ qua." }
```

---

## Response Format chuẩn

```json
{
  "success": true,
  "message": "Mô tả kết quả (tuỳ endpoint)",
  "data": { },
  "timestamp": "2026-05-21T10:30:00Z"
}
```

### PagedResult\<T\>

```json
{
  "items": [...],
  "totalCount": 50,
  "page": 1,
  "pageSize": 20,
  "totalPages": 3
}
```

---

## HTTP Status Codes

| Code | Ý nghĩa |
|---|---|
| 200 | Thành công |
| 201 | Tạo mới thành công |
| 400 | Dữ liệu không hợp lệ / vi phạm business rule |
| 401 | Chưa đăng nhập / token hết hạn |
| 403 | Không đủ quyền |
| 404 | Không tìm thấy |
| 500 | Lỗi server |

---

## Lưu ý thực tế

| Vấn đề | Ghi chú |
|---|---|
| JWT Algorithm | **HMAC-SHA256** (không phải RSA như ban đầu thiết kế) |
| Status type trong DB | **INT** (C# Enum), frontend nhận **string** (`.ToString()`) |
| Commission rate | Mặc định cứng **2%** — TODO: đọc từ CommissionRules table |
| Campaign API | **Chưa implement** — `/chien-dich` frontend dùng mock data |
| CCCD encryption | **Chưa implement** — TODO AES-256 |
| `FinalPrice` | **Computed trong C#** (`AgreedPrice - DiscountAmount`) |
