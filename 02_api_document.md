# API DOCUMENT — PHƯƠNG NAM CRM
## RESTful API — C# .NET 9 | Base URL: `http://localhost:8080/api/v1`
## Trạng thái thực tế tính đến 29/05/2026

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
| | **ACCOUNT** | | | |
| 5 | GET | `/account/profile` | ✅ Any | ✅ |
| 6 | PATCH | `/account/profile` | ✅ Any | ✅ |
| 7 | POST | `/account/change-password` | ✅ Any | ✅ |
| | **PROPERTIES** | | | |
| 8 | GET | `/properties` | ✅ Any | ✅ |
| 9 | GET | `/properties/{id}` | ✅ Any | ✅ |
| 10 | PATCH | `/properties/{id}/status` | QuanLy, GiamDoc | ✅ |
| 11 | PUT | `/properties/{id}` | QuanLy, GiamDoc | ✅ |
| 12 | GET | `/properties/statistics` | ✅ Any | ✅ |
| | **CUSTOMERS** | | | |
| 13 | GET | `/customers` | ✅ Any | ✅ |
| 14 | GET | `/customers/{id}` | ✅ Any | ✅ (CCCD decrypt theo quyền) |
| 15 | POST | `/customers` | ✅ Any | ✅ |
| 16 | PUT | `/customers/{id}` | ✅ Any | ✅ |
| 17 | POST | `/customers/{id}/activities` | ✅ Any | ✅ |
| | **TRANSACTIONS** | | | |
| 18 | GET | `/transactions` | ✅ Any | ✅ |
| 19 | GET | `/transactions/{id}` | ✅ Any | ✅ |
| 20 | POST | `/transactions` | ✅ Any | ✅ |
| 21 | PATCH | `/transactions/{id}/status` | QuanLy, GiamDoc | ✅ |
| | **PROJECTS** | | | |
| 22 | GET | `/projects` | ✅ Any | ✅ |
| 23 | GET | `/projects/{id}` | ✅ Any | ✅ |
| 24 | POST | `/projects` | QuanLy, GiamDoc | ✅ |
| 25 | POST | `/projects/{id}/subdivisions` | QuanLy, GiamDoc | ✅ |
| | **COMMISSIONS** | | | |
| 26 | GET | `/commissions` | ✅ Any | ✅ |
| | **CAMPAIGNS** | | | |
| 27 | GET | `/campaigns` | ✅ Any | ✅ |
| 28 | GET | `/campaigns/stats` | ✅ Any | ✅ |
| 29 | GET | `/campaigns/{id}` | ✅ Any | ✅ |
| 30 | POST | `/campaigns` | ✅ Any | ✅ |
| 31 | PATCH | `/campaigns/{id}` | ✅ Any | ✅ |
| 32 | POST | `/campaigns/{id}/leads` | ✅ Any | ✅ |
| 33 | DELETE | `/campaigns/{id}/leads/{customerId}` | ✅ Any | ✅ |
| | **DEV** | | | |
| 34 | POST | `/dev/seed` | ❌ Public (Dev only) | ✅ |
| 35 | POST | `/dev/seed-campaigns` | ❌ Public (Dev only) | ✅ |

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

## 2. Account (Tài khoản cá nhân)

### GET `/account/profile`
`Authorization: Bearer {token}`

**Response 200:**
```json
{
  "success": true,
  "data": {
    "userId": 1,
    "fullName": "Nguyễn Văn Giám Đốc",
    "email": "giamdoc@phuongnam.vn",
    "phoneNumber": "0901234567",
    "avatarUrl": null,
    "role": "GiamDoc",
    "createdAt": "2026-05-21T09:23:18Z",
    "updatedAt": "2026-05-29T10:00:00Z"
  }
}
```

---

### PATCH `/account/profile`
`Authorization: Bearer {token}`

**Request:**
```json
{
  "fullName": "Nguyễn Văn Giám Đốc",
  "phoneNumber": "0901234567",
  "avatarUrl": "https://example.com/avatar.jpg"
}
```

**Response 200:** `{ "success": true, "message": "Cập nhật thông tin thành công." }`

---

### POST `/account/change-password`
`Authorization: Bearer {token}`

> ⚡ Tự động invalidate `RefreshToken` sau khi đổi mật khẩu thành công.

**Request:**
```json
{
  "currentPassword": "Admin@2025",
  "newPassword": "NewPass@2026",
  "confirmPassword": "NewPass@2026"
}
```

**Response 200:** `{ "success": true, "message": "Đổi mật khẩu thành công. Vui lòng đăng nhập lại." }`

**Response 400 (sai mật khẩu hiện tại):**
```json
{ "success": false, "message": "Mật khẩu hiện tại không đúng." }
```

---

## 3. Properties (Giỏ hàng)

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
        "officialPrice": 8500000000,
        "pricePerM2": 38636363,
        "saleStatus": "Available",
        "constructionStatus": "Hoàn thiện"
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
    }
  ]
}
```

---

## 4. Customers (Khách hàng)

### GET `/customers`

**Query parameters:** `leadStatus`, `assignedSalesId`, `search`, `page`, `pageSize`

> 🔒 **CCCD (IdentityNumber):** Luôn trả về `"***ENCRYPTED***"` trong danh sách.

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
        "identityNumber": "***ENCRYPTED***",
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

### GET `/customers/{id}`

> 🔒 **CCCD decrypt policy:**
> - `GiamDoc`, `QuanLy`: luôn thấy CCCD rõ
> - `Sales`: chỉ thấy nếu được assign (`AssignedSalesId == currentUserId`)
> - Các role khác: nhận `"***ENCRYPTED***"`

**Response 200:**
```json
{
  "success": true,
  "data": {
    "customerId": 1,
    "fullName": "Trần Văn An",
    "identityNumber": "079123456789",
    "leadStatus": "Negotiating",
    "activities": [...]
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
  "identityNumber": "079123456789",
  "leadSourceId": 1,
  "budgetMin": 5000000000,
  "budgetMax": 9000000000,
  "interestedAreas": "London,Paris"
}
```

> ⚡ `identityNumber` được tự động mã hóa AES-256-GCM trước khi lưu DB.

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

## 5. Transactions (Giao dịch)

### GET `/transactions`

**Query parameters:** `customerId`, `propertyId`, `salesUserId`, `status`, `page`, `pageSize`

**Status values:** `Draft`, `PendingApproval`, `Approved`, `Deposited`, `Contracted`, `Completed`, `Cancelled`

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
    }
  ]
}
```

**Response 201:** `{ "success": true, "message": "Tạo giao dịch thành công.", "data": 1 }`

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

**Status Flow:**
```
Draft → PendingApproval → Approved → Completed
                       ↘ Cancelled
```

---

## 6. Projects (Dự án)

### GET `/projects`
**Response 200:** Danh sách dự án + số phân khu, tổng lô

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

### POST `/projects/{id}/subdivisions`
`Roles: QuanLy, GiamDoc`

---

## 7. Commissions (Hoa hồng)

### GET `/commissions?page=1&pageSize=20`

**Response 200:**
```json
{
  "success": true,
  "data": {
    "items": [
      {
        "commissionId": 1,
        "salesName": "Nguyễn Văn Sales",
        "propertyCode": "LDN-BT-01",
        "agreedPrice": 8500000000,
        "commissionRate": 0.02,
        "commissionAmount": 170000000,
        "status": "PENDING"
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

## 8. Campaigns (Chiến dịch Marketing)

### GET `/campaigns`

**Query parameters:** `status`, `channel`, `search`, `page`, `pageSize`

**Response 200:**
```json
{
  "success": true,
  "data": {
    "items": [
      {
        "campaignId": 1,
        "name": "Facebook Ads Q2/2026",
        "channel": "Facebook Ads",
        "budget": 50000000,
        "spent": 32000000,
        "leadCount": 47,
        "status": "Active",
        "startDate": "2026-04-01",
        "endDate": "2026-06-30",
        "createdByName": "Nguyễn Văn Giám Đốc"
      }
    ],
    "totalCount": 5,
    "page": 1,
    "pageSize": 20,
    "totalPages": 1
  }
}
```

---

### GET `/campaigns/stats`

**Response 200:**
```json
{
  "success": true,
  "data": {
    "totalCampaigns": 5,
    "activeCampaigns": 2,
    "totalBudget": 210000000,
    "totalSpent": 113000000,
    "totalLeads": 185,
    "byChannel": [
      { "channel": "Facebook Ads", "leadCount": 47, "campaignCount": 1, "totalSpent": 32000000 },
      { "channel": "Zalo OA", "leadCount": 63, "campaignCount": 1, "totalSpent": 18000000 }
    ]
  }
}
```

---

### GET `/campaigns/{id}`
**Response 200:** Chi tiết chiến dịch + `leads[]` (danh sách khách hàng)

---

### POST `/campaigns`

**Request:**
```json
{
  "name": "Google Ads Q3/2026",
  "description": "Chiến dịch tìm kiếm từ khóa BDS Bình Chánh",
  "channel": "Google Ads",
  "budget": 80000000,
  "startDate": "2026-07-01",
  "endDate": "2026-09-30"
}
```

**CampaignStatus values:** `Planning`, `Active`, `Paused`, `Ended`, `Cancelled`

**Response 201:** `{ "success": true, "message": "Tạo chiến dịch thành công.", "data": { ...campaign } }`

---

### PATCH `/campaigns/{id}`

**Request (partial update):**
```json
{
  "status": "Active",
  "spent": 35000000,
  "name": "Facebook Ads Q2 (cập nhật)"
}
```

---

### POST `/campaigns/{id}/leads`

**Request:**
```json
{
  "customerId": 3,
  "note": "Khách từ form landing page"
}
```

**Response 200:** `{ "success": true, "message": "Thêm lead thành công." }`

---

### DELETE `/campaigns/{id}/leads/{customerId}`
**Response 200:** `{ "success": true, "message": "Xóa lead khỏi chiến dịch thành công." }`

---

## 9. Dev (Development Only)

### POST `/dev/seed`
> ⚠️ Chỉ hoạt động trong môi trường `Development`. Idempotent.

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

---

### POST `/dev/seed-campaigns`
> ⚠️ Chỉ hoạt động trong môi trường `Development`. Idempotent.

**Response 200:**
```json
{
  "message": "Seed campaigns thành công!",
  "campaigns": 5
}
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
| JWT Algorithm | **HMAC-SHA256** (không phải RSA) |
| Status type trong DB | **INT** (C# Enum), frontend nhận **string** (`.ToString()`) |
| Commission rate | Mặc định cứng **2%** — TODO: đọc từ CommissionRules table |
| CCCD encryption | **AES-256-GCM** — `IEncryptionService`, key từ `Encryption:Key` config |
| CCCD list view | Luôn trả `"***ENCRYPTED***"` — decrypt chỉ ở detail view theo phân quyền |
| `FinalPrice` | **Computed trong C#** (`AgreedPrice - DiscountAmount`) |
| RefreshToken invalidation | Tự động xóa khi user **đổi mật khẩu** (`POST /account/change-password`) |
