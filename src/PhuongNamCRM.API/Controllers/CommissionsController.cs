using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhuongNamCRM.Application.DTOs;
using PhuongNamCRM.Application.Interfaces;

namespace PhuongNamCRM.API.Controllers;

[ApiController]
[Route("api/v1/commissions")]
[Authorize]
public class CommissionsController(ITransactionRepository txRepo) : ControllerBase
{
    // GET /api/v1/commissions?page=1&pageSize=20
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var items = await txRepo.GetCommissionsPagedAsync(page, pageSize, ct);
        var total = await txRepo.GetTotalCommissionsCountAsync(ct);

        var dtos = items.Select(c => new CommissionDto(
            c.CommissionId,
            c.TransactionId,
            c.SalesUser.FullName,
            c.Transaction.Property.TechnicalCode,
            c.Transaction.Property.Subdivision.SubdivisionName,
            c.Transaction.Customer.FullName,
            c.Transaction.AgreedPrice,
            c.CommissionRate,
            c.CommissionAmount,
            c.Status,
            c.PaidAt,
            c.CreatedAt));

        return Ok(ApiResponse.Ok(new PagedResultDto<CommissionDto>(
            dtos, total, page, pageSize,
            (int)Math.Ceiling((double)total / pageSize))));
    }
}
