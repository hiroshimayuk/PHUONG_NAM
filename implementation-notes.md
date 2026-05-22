# IMPLEMENTATION NOTES — PHƯƠNG NAM CRM
## Những gì AI quyết định, thay đổi, đánh đổi, và cần biết khi review
> Cập nhật: 21/05/2026

---

## 1. Quyết định ngoài spec
> *AI tự ra, spec không có.*

### ⚡ Repository Pattern thay CQRS/MediatR
Spec ban đầu vẽ architecture với MediatR (Commands/Queries/Handlers). Thực tế implement **Repository Pattern trực tiếp** — Controller gọi thẳng `IRepository` mà không qua Handler.

**Lý do:** MediatR tốt cho team lớn/microservices, nhưng với 1 developer và deadline nhanh thì thêm 2 lớp abstraction (Command + Handler) cho mỗi operation là over-engineering.

---

### ⚡ DevController.cs — Seed endpoint `/api/v1/dev/seed`
Không có trong spec. AI tạo ra để nhét 50 lô + 8 khách hàng vào DB mà không cần viết migration seed phức tạp.

- **Idempotent:** check `db.Projects.Any()` trước khi seed
- **AllowAnonymous** trong Development — **PHẢI** xóa hoặc bảo vệ trước khi production

---

### ⚡ Auto-create Commission khi tạo Transaction
`TransactionRepository.CreateAsync()` tự động tạo bản ghi `Commission` với rate cứng **2%** ngay khi transaction được tạo.

Spec chỉ nói "tính hoa hồng" mà không nói khi nào. AI quyết định tạo ngay lúc tạo giao dịch (status = PENDING) thay vì chờ Approved/Completed.

---

### ⚡ Auto-update Property.SaleStatus trong TransactionsController
Khi:
- `POST /transactions` → Property tự chuyển sang `Deposited`
- `PATCH /transactions/{id}/status` với `Completed` → Property → `Sold`
- `PATCH /transactions/{id}/status` với `Cancelled` → Property → `Available`

Spec không đề cập side effect này. AI thêm vào để đảm bảo tính nhất quán giỏ hàng.

---

### ⚡ Gộp file để giảm số lượng file
| Thiết kế gốc | Thực tế |
|---|---|
| `IPropertyRepository.cs`, `ICustomerRepository.cs`... (6 files) | Gộp thành `IRepositories.cs` (1 file + filter records) |
| `PropertyDto.cs`, `CustomerDto.cs`... (nhiều files) | Gộp thành `AppDtos.cs` (1 file ~230 dòng) |
| `CustomerRepository.cs` (file riêng) | Nằm trong `UserRepository.cs` cùng file |
| `ProjectRepository.cs` (file riêng) | Nằm trong `TransactionRepository.cs` cùng file |

---

### ⚡ Trang `/chien-dich` dùng mock data frontend
Backend không có `CampaignsController`. Dữ liệu chiến dịch trên trang `/chien-dich` là **hardcode trong component** (5 campaigns, 6 lead sources). Sẽ replace bằng API thật sau.

---

## 2. Thay đổi so với yêu cầu
> *Chỗ phải đổi vì thực tế khác spec.*

### 🔄 Status lưu là INT thay NVARCHAR trong DB
Schema gốc: `SaleStatus NVARCHAR(30) DEFAULT 'AVAILABLE'`  
Thực tế: `SaleStatus INT DEFAULT 0` ← **EF Core tự map C# Enum → INT**

**Hệ quả:** Frontend nhận **PascalCase string** (`"Available"`, `"Draft"`) do C# `.ToString()` tự convert, không phải UPPERCASE như trong spec API (`"AVAILABLE"`, `"DRAFT"`). Filter query cũng dùng PascalCase.

---

### 🔄 JWT: HMAC-SHA256 thay RSA
Spec: RSA-signed JWT (`JwtExtensions.cs` với private key)  
Thực tế: **HMAC-SHA256** với `Jwt:SecretKey` trong `appsettings.json`

**Lý do:** RSA cần quản lý key pair phức tạp hơn, không cần thiết cho giai đoạn MVP khi chỉ có 1 server.

---

### 🔄 `FinalPrice` tính trong C#, không phải SQL computed column
Schema gốc: `FinalPrice AS (AgreedPrice - DiscountAmount)` — SQL computed column  
Thực tế: `FinalPrice` là **C# computed property** trong entity `Transaction.cs`:
```csharp
public decimal FinalPrice => AgreedPrice - DiscountAmount;
```
EF Core không lưu vào DB, tính khi truy xuất.

---

### 🔄 Doanh thu báo cáo tính từ `Properties`, không từ `Transactions`
Spec gợi ý doanh thu = tổng `Transaction.FinalPrice` (WHERE Completed).  
Thực tế: `PropertyRepository.GetStatisticsBySubdivisionAsync()` tính:
```csharp
g.Where(p => p.SaleStatus == SaleStatus.Sold).Sum(p => p.OfficialPrice ?? 0)
```
**Kết quả:** ₫75.6 tỷ là tổng `OfficialPrice` của 10 lô có `SaleStatus = Sold` được seed sẵn — không qua luồng Transaction nào. Đây là "doanh thu tiềm năng giỏ hàng", không phải doanh thu hợp đồng thực tế.

---

### 🔄 `/properties/statistics` không giới hạn Role
Spec: `Roles: GiamDoc, QuanLy`  
Thực tế: `[Authorize]` (any authenticated user) — vì Dashboard cần gọi endpoint này để hiển thị stats cho tất cả user.

---

### 🔄 `GET /customers` search theo `phoneNumber` lẫn `fullName`
Spec chỉ đề cập search. Thực tế implement:
```csharp
.Where(c => c.FullName.Contains(filter.Search) || c.PhoneNumber.Contains(filter.Search))
```

---

## 3. Tradeoff
> *Cân nhắc tốc độ vs đơn giản vs hợp lý.*

### ⚖️ Repository Pattern vs CQRS
| | Repository Pattern ✅ dùng | CQRS/MediatR ❌ bỏ |
|---|---|---|
| Lines of code | Ít hơn ~40% | Nhiều hơn (Command + Handler + Query mỗi operation) |
| Tốc độ build | Nhanh | Chậm hơn |
| Testability | Khó mock hơn | Dễ test từng Handler độc lập |
| Phù hợp | Team nhỏ, MVP | Team lớn, microservices |

**Quyết định:** Chọn đơn giản. Nếu scale lên sau này, refactor sang CQRS từng phần cũng được.

---

### ⚖️ Gộp file vs tách file
Gộp `IRepositories.cs` và `AppDtos.cs` giúp ít file hơn, nhưng:
- File `AppDtos.cs` dài ~230 dòng — vẫn trong ngưỡng chấp nhận
- Nếu dự án lớn hơn, nên tách ra theo module (Properties/, Customers/...)

---

### ⚖️ Commission rate hardcode 2%
```csharp
CommissionRate = 0.02m  // TODO: đọc từ CommissionRules table theo PropertyTypeId
```
Đơn giản và chạy được ngay. Nhưng không đúng spec — `CommissionRules` table đã có trong DB, chỉ cần query thêm. **Risk:** Sales nhà phố (NP) và biệt thự (BT) có thể có rate khác nhau.

---

### ⚖️ DevController AllowAnonymous
Tiện cho development, nhưng **quên xóa trước production = security hole**.  
**Giải pháp đề xuất:** Wrap trong `#if DEBUG` hoặc check `env.IsDevelopment()` + thêm IP whitelist.

---

### ⚖️ Seed data SaleStatus bypass Transaction workflow
10 lô được seed với `SaleStatus = Sold` trực tiếp (không có Transaction tương ứng). Dẫn đến:
- Báo cáo doanh thu hiển thị ₫75.6 tỷ ngay từ đầu (không phản ánh giao dịch thực)
- Bảng `PropertyStatusHistories` **không có record** cho 10 lô này (history bị thiếu)
- **Chấp nhận được** cho mục đích demo/dev, cần xóa hoặc có TX thật trước UAT

---

## 4. Anything else
> *Mọi thứ bạn nên biết khi review.*

### 📌 Thứ tự khởi động bắt buộc
```
1. SQL Server (MSI\SQLEXPRESS) phải đang chạy
2. dotnet run --project src/PhuongNamCRM.API   → port 8080
3. cd frontend && npm run dev                  → port 3000
4. POST http://localhost:8080/api/v1/dev/seed  → chỉ lần đầu
```

---

### 📌 3 tài khoản demo — cùng password

| Email | Password | Role | Quyền đặc biệt |
|---|---|---|---|
| `giamdoc@phuongnam.vn` | `Admin@2025` | GiamDoc | Duyệt mọi thứ |
| `quanly@phuongnam.vn` | `Admin@2025` | QuanLy | Duyệt giao dịch, cập nhật trạng thái |
| `sales@phuongnam.vn` | `Admin@2025` | Sales | Tạo giao dịch, quản lý khách hàng |

---

### 📌 CORS chỉ cho phép `localhost:3000`
`Program.cs` configure CORS policy chỉ allow `http://localhost:3000`. Nếu đổi port frontend → phải sửa.

---

### 📌 Swagger UI có sẵn
`http://localhost:8080/swagger` — có thể test API trực tiếp sau khi Authorize bằng JWT từ `/auth/login`.

---

### 📌 `custRepo` unused trong TransactionsController
```
warning CS9113: Parameter 'custRepo' is unread.
```
Constructor inject `ICustomerRepository` nhưng chưa dùng (dự tính dùng để validate customer). Warning vô hại, không ảnh hưởng runtime.

---

### 📌 Những thứ trong DB nhưng chưa có API
| Entity | DB | API | Frontend |
|---|---|---|---|
| `Campaigns` | ✅ | ❌ | Mock data |
| `Leads` | ✅ | ❌ | — |
| `DiscountPolicies` | ✅ | ❌ | — |
| `CommissionRules` | ✅ | ❌ | — |

---

### 📌 EF Core Migration đã apply — không tự chạy lại
`Program.cs` có `db.Database.MigrateAsync()` khi startup. Nếu thêm entity mới:
```powershell
dotnet ef migrations add TenMigration --project src/PhuongNamCRM.Infrastructure --startup-project src/PhuongNamCRM.API
dotnet ef database update --project src/PhuongNamCRM.Infrastructure --startup-project src/PhuongNamCRM.API
```

---

### 📌 Frontend token persistence
JWT được lưu trong `localStorage` (`pn_token`, `pn_refresh_token`, `pn_user`). Khi close tab, session vẫn còn. Không dùng `httpOnly cookie` — trade-off XSS risk vs simplicity cho MVP.
