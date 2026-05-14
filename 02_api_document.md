# API DOCUMENT — PHƯƠNG NAM CRM
## RESTful API — C# .NET Core | Base URL: `/api/v1`

---

## 1. LUỒNG XÁC THỰC (Authentication Flow)

### 1.1 Đăng nhập
**POST** `/api/v1/auth/login`

**Request Body:**
```json
{
  "email": "sales01@phuongnam.vn",
  "password": "P@ssw0rd123"
}
```

**Response 200 OK:**
```json
{
  "success": true,
  "data": {
    "accessToken": "eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9...",
    "refreshToken": "dGhpcyBpcyBhIHJlZnJlc2ggdG9rZW4...",
    "expiresIn": 3600,
    "user": {
      "userId": 5,
      "fullName": "Nguyễn Văn Sales",
      "email": "sales01@phuongnam.vn",
      "role": "Sales",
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

### 1.2 Làm mới Access Token
**POST** `/api/v1/auth/refresh-token`

**Request Body:**
```json
{ "refreshToken": "dGhpcyBpcyBhIHJlZnJlc2ggdG9rZW4..." }
```

**Response 200:**
```json
{
  "success": true,
  "data": {
    "accessToken": "eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expiresIn": 3600
  }
}
```

---

### 1.3 Đăng xuất
**POST** `/api/v1/auth/logout`  
**Headers:** `Authorization: Bearer {accessToken}`

**Response 200:**
```json
{ "success": true, "message": "Đăng xuất thành công." }
```

---

### 1.4 Lấy thông tin user hiện tại
**GET** `/api/v1/auth/me`  
**Headers:** `Authorization: Bearer {accessToken}`

**Response 200:**
```json
{
  "success": true,
  "data": {
    "userId": 5,
    "fullName": "Nguyễn Văn Sales",
    "email": "sales01@phuongnam.vn",
    "role": "Sales",
    "phoneNumber": "0901234567"
  }
}
```

---

## 2. LUỒNG GIỎ HÀNG / BẤT ĐỘNG SẢN (Inventory Flow)

> **Phân quyền:** `[Authorize(Roles = "GiamDoc,QuanLy,Sales")]`

### 2.1 Lấy danh sách lô đất (có filter & phân trang)
**GET** `/api/v1/properties`

**Query Parameters:**

| Tham số | Kiểu | Mô tả |
|---|---|---|
| `projectId` | int | Lọc theo dự án |
| `subdivisionId` | int | Lọc theo phân khu |
| `saleStatus` | string | AVAILABLE, RESERVED, DEPOSITED, SOLD |
| `propertyTypeId` | int | Loại BĐS |
| `minPrice` | long | Giá tối thiểu (VND) |
| `maxPrice` | long | Giá tối đa (VND) |
| `page` | int | Trang (default: 1) |
| `pageSize` | int | Số bản ghi/trang (default: 20) |
| `sortBy` | string | `price`, `area`, `code` |
| `sortDir` | string | `asc`, `desc` |

**Response 200:**
```json
{
  "success": true,
  "data": {
    "items": [
      {
        "propertyId": 101,
        "technicalCode": "GV3.1.2",
        "commercialCode": "L12",
        "subdivision": "London",
        "propertyType": "Biệt Thự",
        "landArea": 185.5,
        "floorArea": 320.0,
        "frontage": 8.5,
        "direction": "Đông Nam",
        "officialPrice": 8500000000,
        "pricePerM2": 45822000,
        "priceRumorMin": 8000000000,
        "priceRumorMax": 9000000000,
        "saleStatus": "AVAILABLE",
        "constructionStatus": "Đang thi công",
        "legalStatus": "Đã có sổ"
      }
    ],
    "totalCount": 250,
    "page": 1,
    "pageSize": 20,
    "totalPages": 13
  }
}
```

---

### 2.2 Lấy chi tiết một lô
**GET** `/api/v1/properties/{propertyId}`

**Response 200:**
```json
{
  "success": true,
  "data": {
    "propertyId": 101,
    "technicalCode": "GV3.1.2",
    "commercialCode": "L12",
    "project": { "projectId": 1, "projectName": "Ecocity Premia" },
    "subdivision": { "subdivisionId": 2, "subdivisionName": "London" },
    "propertyType": "Biệt Thự",
    "constructionStatus": "Đang thi công",
    "landArea": 185.5,
    "floorArea": 320.0,
    "frontage": 8.5,
    "direction": "Đông Nam",
    "officialPrice": 8500000000,
    "priceRumorMin": 8000000000,
    "priceRumorMax": 9000000000,
    "saleStatus": "AVAILABLE",
    "legalStatus": "Đã có sổ",
    "notes": null,
    "statusHistory": [
      {
        "oldStatus": null,
        "newStatus": "AVAILABLE",
        "changedBy": "Admin",
        "changedAt": "2024-01-10T08:00:00Z"
      }
    ]
  }
}
```

---

### 2.3 Cập nhật trạng thái lô đất ⭐
**PATCH** `/api/v1/properties/{propertyId}/status`  
**Headers:** `Authorization: Bearer {accessToken}`  
**Roles:** `QuanLy, GiamDoc`

**Request Body:**
```json
{
  "newStatus": "RESERVED",
  "reason": "Khách hàng đặt cọc ngày 20/05/2025"
}
```

**Status Flow hợp lệ:**
```
AVAILABLE → RESERVED → DEPOSITED → SOLD
AVAILABLE → LOCKED (khóa tạm thời)
RESERVED  → AVAILABLE (hủy đặt)
```

**Response 200:**
```json
{
  "success": true,
  "message": "Cập nhật trạng thái thành công.",
  "data": {
    "propertyId": 101,
    "oldStatus": "AVAILABLE",
    "newStatus": "RESERVED",
    "updatedAt": "2025-05-20T10:30:00Z"
  }
}
```

**Response 400 (vi phạm luồng trạng thái):**
```json
{
  "success": false,
  "message": "Không thể chuyển từ DEPOSITED sang AVAILABLE. Vui lòng liên hệ Quản lý."
}
```

**Response 409 (đã có giao dịch):**
```json
{
  "success": false,
  "message": "Lô đất này đang có giao dịch đang chờ xử lý."
}
```

---

### 2.4 Cập nhật thông tin lô (Admin/QuanLy)
**PUT** `/api/v1/properties/{propertyId}`  
**Roles:** `GiamDoc, QuanLy`

**Request Body:**
```json
{
  "officialPrice": 9000000000,
  "priceRumorMin": 8500000000,
  "priceRumorMax": 9500000000,
  "constructionStatusId": 3,
  "notes": "Cập nhật tiến độ tháng 5"
}
```

---

### 2.5 Thống kê giỏ hàng theo phân khu
**GET** `/api/v1/properties/statistics`  
**Roles:** `GiamDoc, QuanLy`

**Response 200:**
```json
{
  "success": true,
  "data": [
    {
      "subdivisionId": 2,
      "subdivisionName": "London",
      "total": 80,
      "available": 45,
      "reserved": 10,
      "deposited": 8,
      "sold": 17,
      "totalRevenue": 145000000000
    },
    {
      "subdivisionId": 3,
      "subdivisionName": "Paris",
      "total": 60,
      "available": 20,
      "reserved": 5,
      "deposited": 12,
      "sold": 23,
      "totalRevenue": 189000000000
    }
  ]
}
```

---

## 3. LUỒNG KHÁCH HÀNG (CRM Flow)

### 3.1 Tạo khách hàng mới
**POST** `/api/v1/customers`  
**Roles:** `Sales, QuanLy, GiamDoc`

**Request Body:**
```json
{
  "fullName": "Trần Thị B",
  "phoneNumber": "0909123456",
  "email": "tranthib@gmail.com",
  "leadSourceId": 1,
  "budgetMin": 5000000000,
  "budgetMax": 10000000000,
  "interestedAreas": "London,Paris",
  "priority": 1
}
```

### 3.2 Ghi nhật ký chăm sóc
**POST** `/api/v1/customers/{customerId}/activities`

**Request Body:**
```json
{
  "activityType": "CALL",
  "subject": "Giới thiệu lô London L12",
  "description": "Khách hàng quan tâm, yêu cầu xem thực địa",
  "scheduledAt": "2025-05-22T09:00:00Z",
  "nextAction": "Sắp xếp đi xem đất"
}
```

---

## 4. LUỒNG GIAO DỊCH (Transaction Flow)

### 4.1 Tạo giao dịch mới
**POST** `/api/v1/transactions`  
**Roles:** `Sales`

**Request Body:**
```json
{
  "propertyId": 101,
  "customerId": 25,
  "agreedPrice": 8200000000,
  "discountPolicyId": 2,
  "paymentSchedules": [
    { "installmentNo": 1, "description": "Tiền cọc", "percentage": 5, "amount": 100000000, "dueDate": "2025-05-25" },
    { "installmentNo": 2, "description": "Đợt 1 - 30%", "percentage": 30, "amount": 2460000000, "dueDate": "2025-06-15" },
    { "installmentNo": 3, "description": "Ngân hàng giải ngân 70%", "percentage": 65, "amount": 5330000000, "dueDate": "2025-08-01", "paymentMethod": "BANK_LOAN" }
  ]
}
```

### 4.2 Phê duyệt giao dịch (Quản lý)
**PATCH** `/api/v1/transactions/{transactionId}/approve`  
**Roles:** `QuanLy, GiamDoc`

**Request Body:**
```json
{ "decision": "APPROVED", "note": "Chiết khấu hợp lệ theo chính sách Q2/2025" }
```

---

## 5. CHUẨN RESPONSE FORMAT

```json
{
  "success": true | false,
  "message": "Mô tả kết quả (nếu có)",
  "data": { ... },
  "errors": ["Chi tiết lỗi validation (nếu có)"],
  "timestamp": "2025-05-20T10:30:00Z"
}
```

## 6. HTTP STATUS CODES

| Code | Ý nghĩa |
|---|---|
| 200 | Thành công |
| 201 | Tạo mới thành công |
| 400 | Dữ liệu đầu vào không hợp lệ |
| 401 | Chưa xác thực |
| 403 | Không có quyền |
| 404 | Không tìm thấy |
| 409 | Xung đột dữ liệu |
| 500 | Lỗi hệ thống |
