using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using PhuongNamCRM.API.Hubs;
using PhuongNamCRM.Application.DTOs;
using PhuongNamCRM.Application.Interfaces;
using PhuongNamCRM.Domain.Entities;
using PhuongNamCRM.Domain.Enums;
using System.Security.Claims;

namespace PhuongNamCRM.API.Controllers;


[ApiController]
[Route("api/v1/transactions")]
[Authorize]
public class TransactionsController(
    ITransactionRepository txRepo,
    IPropertyRepository propRepo,
    ICustomerRepository custRepo,
    IHubContext<NotificationHub> hubContext) : ControllerBase
{
    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

    // GET /api/v1/transactions?status=Draft&page=1&pageSize=20
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] TransactionFilter filter, CancellationToken ct)
    {
        var (items, total) = await txRepo.GetPagedAsync(filter, ct);
        var dtos = items.Select(MapToListItem);
        var pageSize = filter.PageSize;
        return Ok(ApiResponse.Ok(new PagedResultDto<TransactionListItemDto>(
            dtos, total, filter.Page, pageSize,
            (int)Math.Ceiling((double)total / pageSize))));
    }

    // GET /api/v1/transactions/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var tx = await txRepo.GetByIdAsync(id, ct);
        if (tx is null) return NotFound(ApiResponse.Fail("Không tìm thấy giao dịch."));
        return Ok(ApiResponse.Ok(MapToDetail(tx)));
    }

    // POST /api/v1/transactions
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTransactionDto dto, CancellationToken ct)
    {
        // Validate property available
        var property = await propRepo.GetByIdAsync(dto.PropertyId, ct);
        if (property is null) return NotFound(ApiResponse.Fail("Không tìm thấy lô đất."));
        if (property.SaleStatus != SaleStatus.Available && property.SaleStatus != SaleStatus.Reserved)
            return BadRequest(ApiResponse.Fail($"Lô đang ở trạng thái '{property.SaleStatus}', không thể tạo giao dịch."));

        var transaction = new Transaction
        {
            PropertyId = dto.PropertyId,
            CustomerId = dto.CustomerId,
            SalesUserId = CurrentUserId,
            AgreedPrice = dto.AgreedPrice,
            DiscountPolicyId = dto.DiscountPolicyId,
            DiscountAmount = 0,
            Status = TransactionStatus.Draft,
        };

        var schedules = dto.PaymentSchedules.Select(s => new PaymentSchedule
        {
            InstallmentNo = s.InstallmentNo,
            Description = s.Description,
            Percentage = s.Percentage,
            Amount = s.Amount,
            DueDate = s.DueDate,
            PaymentMethod = s.PaymentMethod,
            Status = "PENDING"
        });

        var created = await txRepo.CreateAsync(transaction, schedules, ct);

        // Update property status to Deposited
        await propRepo.UpdateStatusAsync(dto.PropertyId, SaleStatus.Deposited, CurrentUserId,
            "Tạo giao dịch mới", ct);

        return CreatedAtAction(nameof(GetById), new { id = created.TransactionId },
            ApiResponse.Ok(created.TransactionId, "Tạo giao dịch thành công."));
    }

    // PATCH /api/v1/transactions/{id}/status
    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Sales,QuanLy,GiamDoc,Admin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] ApproveTransactionDto dto, CancellationToken ct)
    {
        var tx = await txRepo.GetByIdAsync(id, ct);
        if (tx is null) return NotFound(ApiResponse.Fail("Không tìm thấy giao dịch."));

        if (!Enum.TryParse<TransactionStatus>(dto.Decision, true, out var newStatus))
            return BadRequest(ApiResponse.Fail("Trạng thái không hợp lệ."));

        // Phân quyền chi tiết
        var isSales = User.IsInRole("Sales");
        if (isSales)
        {
            if (tx.SalesUserId != CurrentUserId)
                return StatusCode(403, ApiResponse.Fail("Bạn chỉ có thể gửi duyệt giao dịch của chính mình."));
            
            if (newStatus != TransactionStatus.PendingApproval && newStatus != TransactionStatus.Cancelled)
                return StatusCode(403, ApiResponse.Fail("Sales chỉ có quyền Gửi duyệt (PendingApproval) hoặc Hủy."));
        }

        await txRepo.UpdateStatusAsync(id, newStatus, CurrentUserId, ct);

        // If approved → property Sold; if cancelled → property back to Available
        if (newStatus == TransactionStatus.Approved)
        {
            await hubContext.Clients.All.SendAsync("ReceiveNotification", new NotificationMessage(
                "Giao dịch được duyệt", 
                $"Giao dịch #{tx.TransactionId} (KH: {tx.Customer.FullName}) đã được giám đốc duyệt.", 
                "success", 
                DateTime.UtcNow), ct);
        }
        else if (newStatus == TransactionStatus.Completed)
        {
            await propRepo.UpdateStatusAsync(tx.PropertyId, SaleStatus.Sold, CurrentUserId, "Giao dịch hoàn tất", ct);
            await hubContext.Clients.All.SendAsync("ReceiveNotification", new NotificationMessage(
                "Giao dịch hoàn tất", 
                $"Giao dịch #{tx.TransactionId} (KH: {tx.Customer.FullName}) đã hoàn tất thủ tục.", 
                "success", 
                DateTime.UtcNow), ct);
        }
        else if (newStatus == TransactionStatus.Cancelled)
        {
            await propRepo.UpdateStatusAsync(tx.PropertyId, SaleStatus.Available, CurrentUserId, "Giao dịch bị hủy", ct);
            await hubContext.Clients.All.SendAsync("ReceiveNotification", new NotificationMessage(
                "Giao dịch bị từ chối", 
                $"Giao dịch #{tx.TransactionId} (KH: {tx.Customer.FullName}) đã bị từ chối/hủy.", 
                "error", 
                DateTime.UtcNow), ct);
        }

        return Ok(ApiResponse.OkMsg("Cập nhật trạng thái thành công."));
    }

    public record UpdateContractFileDto(string ContractUrl);

    // PATCH /api/v1/transactions/{id}/contract-file
    [HttpPatch("{id:int}/contract-file")]
    public async Task<IActionResult> UpdateContractFile(int id, [FromBody] UpdateContractFileDto dto, CancellationToken ct)
    {
        var tx = await txRepo.GetByIdAsync(id, ct);
        if (tx is null) return NotFound(ApiResponse.Fail("Không tìm thấy giao dịch."));

        await txRepo.UpdateContractUrlAsync(id, dto.ContractUrl, ct);

        return Ok(ApiResponse.OkMsg("Cập nhật file hợp đồng thành công."));
    }

    // ─── Mapping helpers ─────────────────────────────────────────────────────
    private static TransactionListItemDto MapToListItem(Transaction t) => new(
        t.TransactionId,
        t.Property.TechnicalCode,
        t.Property.CommercialCode ?? t.Property.TechnicalCode,
        t.Property.Subdivision.SubdivisionName,
        t.Customer.FullName,
        t.Customer.PhoneNumber,
        t.SalesUser.FullName,
        t.AgreedPrice,
        t.DiscountAmount,
        t.FinalPrice,
        t.Status.ToString(),
        t.ContractNumber,
        t.ContractUrl,
        t.CreatedAt,
        t.ApprovedAt
    );

    private static TransactionDetailDto MapToDetail(Transaction t) => new(
        t.TransactionId,
        new PropertyListItemDto(
            t.Property.PropertyId, t.Property.TechnicalCode, t.Property.CommercialCode,
            t.Property.Subdivision.SubdivisionName, t.Property.Subdivision.Project?.ProjectName ?? "",
            t.Property.PropertyType.TypeName,
            t.Property.LandArea, t.Property.FloorArea, t.Property.Frontage, t.Property.Direction,
            t.Property.OfficialPrice,
            t.Property.LandArea > 0 ? t.Property.OfficialPrice / t.Property.LandArea : null,
            t.Property.PriceRumorMin, t.Property.PriceRumorMax,
            t.Property.SaleStatus.ToString(), t.Property.ConstructionStatus.StatusName,
            t.Property.LegalStatus, t.Property.Notes),
        new CustomerListItemDto(
            t.Customer.CustomerId, t.Customer.FullName, t.Customer.PhoneNumber, t.Customer.Email,
            t.Customer.LeadStatus.ToString(),
            t.Customer.Priority switch { CustomerPriority.Hot => "Hot", CustomerPriority.Warm => "Warm", _ => "Cold" },
            null, t.Customer.InterestedAreas, t.Customer.CreatedAt),
        t.SalesUser.FullName,
        t.AgreedPrice, t.DiscountAmount, t.FinalPrice,
        t.Status.ToString(), t.ContractNumber, t.ContractUrl, t.SignedAt,
        t.CreatedAt, t.ApprovedAt,
        t.ApprovedByUser?.FullName,
        t.PaymentSchedules.Select(s => new PaymentScheduleDto(
            s.ScheduleId, s.InstallmentNo, s.Description, s.Percentage,
            s.Amount, s.DueDate, s.PaymentMethod, s.PaidAmount, s.Status)),
        t.Commission is null ? null : new CommissionDto(
            t.Commission.CommissionId, t.Commission.TransactionId,
            t.SalesUser.FullName, t.Property.TechnicalCode,
            t.Property.Subdivision.SubdivisionName, t.Customer.FullName,
            t.AgreedPrice, t.Commission.CommissionRate, t.Commission.CommissionAmount,
            t.Commission.Status, t.Commission.PaidAt, t.Commission.CreatedAt)
    );
}
