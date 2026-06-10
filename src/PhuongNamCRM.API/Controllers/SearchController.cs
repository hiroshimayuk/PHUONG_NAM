using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhuongNamCRM.Application.DTOs;
using PhuongNamCRM.Application.Interfaces;

namespace PhuongNamCRM.API.Controllers;

[ApiController]
[Route("api/v1/search")]
[Authorize]
public class SearchController(
    IPropertyRepository propRepo,
    ICustomerRepository custRepo,
    ITransactionRepository txRepo) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GlobalSearch([FromQuery] string q, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(q))
            return Ok(ApiResponse.Ok(new { properties = Array.Empty<object>(), customers = Array.Empty<object>(), transactions = Array.Empty<object>() }));

        var propRes = await propRepo.GetPagedAsync(new PropertyFilter { Search = q, Page = 1, PageSize = 5 }, ct);
        var custRes = await custRepo.GetPagedAsync(new CustomerFilter { Search = q, Page = 1, PageSize = 5 }, ct);
        var txRes = await txRepo.GetPagedAsync(new TransactionFilter { Search = q, Page = 1, PageSize = 5 }, ct);

        var properties = propRes.Items.Select(p => new
        {
            Id = p.PropertyId,
            Title = p.CommercialCode ?? p.TechnicalCode,
            Subtitle = p.Subdivision.SubdivisionName,
            Type = "property",
            Link = $"/gio-hang"
        });

        var customers = custRes.Items.Select(c => new
        {
            Id = c.CustomerId,
            Title = c.FullName,
            Subtitle = c.PhoneNumber,
            Type = "customer",
            Link = $"/khach-hang"
        });

        var transactions = txRes.Items.Select(t => new
        {
            Id = t.TransactionId,
            Title = $"GD #{t.TransactionId} - {t.ContractNumber ?? "Chưa có HĐ"}",
            Subtitle = t.Customer.FullName,
            Type = "transaction",
            Link = $"/giao-dich"
        });

        return Ok(ApiResponse.Ok(new
        {
            properties,
            customers,
            transactions
        }));
    }
}
