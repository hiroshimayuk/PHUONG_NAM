using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhuongNamCRM.Application.DTOs;
using PhuongNamCRM.Application.Interfaces;
using PhuongNamCRM.Domain.Enums;
using ClosedXML.Excel;

namespace PhuongNamCRM.API.Controllers;

[ApiController]
[Route("api/v1/properties")]
[Authorize]
public class PropertiesController(IPropertyRepository repo) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PropertyFilter filter, CancellationToken ct)
    {
        var (items, total) = await repo.GetPagedAsync(filter, ct);
        var dtos = items.Select(MapToListDto);
        var totalPages = (int)Math.Ceiling((double)total / filter.PageSize);

        return Ok(ApiResponse.Ok(new PagedResultDto<PropertyListItemDto>(dtos, total, filter.Page, filter.PageSize, totalPages)));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var prop = await repo.GetByIdWithHistoryAsync(id, ct);
        if (prop is null) return NotFound(ApiResponse.Fail("Không tìm thấy bất động sản."));

        return Ok(ApiResponse.Ok(MapToDetailDto(prop)));
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "GiamDoc,QuanLy,Admin,Sales")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdatePropertyStatusDto dto, CancellationToken ct)
    {
        if (!Enum.TryParse<SaleStatus>(dto.NewStatus, true, out var newStatus))
            return BadRequest(ApiResponse.Fail($"Trạng thái '{dto.NewStatus}' không hợp lệ."));

        var prop = await repo.GetByIdWithHistoryAsync(id, ct);
        if (prop is null) return NotFound(ApiResponse.Fail("Không tìm thấy bất động sản."));

        // State machine validation
        var valid = (prop.SaleStatus, newStatus) switch
        {
            (SaleStatus.Available, SaleStatus.Reserved) => true,
            (SaleStatus.Available, SaleStatus.Locked) => true,
            (SaleStatus.Reserved, SaleStatus.Deposited) => true,
            (SaleStatus.Reserved, SaleStatus.Available) => true,
            (SaleStatus.Deposited, SaleStatus.Sold) => true,
            (SaleStatus.Locked, SaleStatus.Available) => true,
            _ => false
        };

        if (!valid)
            return BadRequest(ApiResponse.Fail($"Không thể chuyển từ {prop.SaleStatus} sang {newStatus}."));

        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
        var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "";

        if (prop.SaleStatus == SaleStatus.Reserved && newStatus == SaleStatus.Available && userRole == "Sales")
        {
            var lastReserved = prop.StatusHistory.OrderByDescending(h => h.ChangedAt).FirstOrDefault(h => h.NewStatus == SaleStatus.Reserved.ToString());
            if (lastReserved != null && lastReserved.ChangedByUserId != userId)
            {
                return BadRequest(ApiResponse.Fail("Bạn không thể hủy đặt chỗ của người khác."));
            }
        }

        await repo.UpdateStatusAsync(id, newStatus, userId, dto.Reason, ct);

        return Ok(ApiResponse.Ok(new { PropertyId = id, OldStatus = prop.SaleStatus.ToString(), NewStatus = newStatus.ToString() }));
    }

    [HttpGet("statistics")]
    [Authorize(Roles = "GiamDoc,QuanLy,Sales,Admin")]
    public async Task<IActionResult> Statistics([FromQuery] int? projectId, CancellationToken ct)
    {
        var stats = await repo.GetStatisticsBySubdivisionAsync(projectId, ct);
        var dtos = stats.Select(s => new PropertyStatsDto(s.SubdivisionId, s.SubdivisionName, s.Total,
            s.Available, s.Reserved, s.Deposited, s.Sold, s.TotalRevenue));
        return Ok(ApiResponse.Ok(dtos));
    }

    [HttpPost("import")]
    [Authorize(Roles = "GiamDoc,QuanLy,Admin")]
    public async Task<IActionResult> ImportFromExcel(IFormFile file, [FromServices] IProjectRepository projectRepo, CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            return BadRequest(ApiResponse.Fail("Vui lòng chọn file Excel."));

        var errors = new List<string>();
        var propertiesToInsert = new List<Domain.Entities.Property>();

        var subdivisions = (await projectRepo.GetAllSubdivisionsAsync(ct)).ToList();
        var projects = (await projectRepo.GetAllWithSubdivisionsAsync(ct)).ToList();
        var propTypes = (await repo.GetPropertyTypesAsync(ct)).ToList();
        var constStatuses = (await repo.GetConstructionStatusesAsync(ct)).ToList();
        var existingCodes = await repo.GetExistingTechnicalCodesAsync(ct);

        try
        {
            using var stream = file.OpenReadStream();
            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheets.FirstOrDefault();
            if (worksheet == null) return BadRequest(ApiResponse.Fail("File Excel trống hoặc không đúng định dạng."));

            var rows = worksheet.RowsUsed().Skip(1); // Bỏ qua header (row 1)
            int rowIdx = 2;
            int success = 0;

            foreach (var row in rows)
            {
                var techCode = row.Cell(1).GetString().Trim();
                var commCode = row.Cell(2).GetString().Trim();
                var subCode = row.Cell(3).GetString().Trim();
                var typeCode = row.Cell(4).GetString().Trim();
                var constrCode = row.Cell(5).GetString().Trim();
                var landAreaStr = row.Cell(6).GetString().Trim();
                var priceStr = row.Cell(7).GetString().Trim();
                var floorStr = row.Cell(8).GetString().Trim();
                var blockStr = row.Cell(9).GetString().Trim();
                var bedroomsStr = row.Cell(10).GetString().Trim();

                if (string.IsNullOrEmpty(techCode)) 
                {
                    rowIdx++;
                    continue;
                }

                var subdivision = subdivisions.FirstOrDefault(s => s.SubdivisionCode.Equals(subCode, StringComparison.OrdinalIgnoreCase) || s.SubdivisionName.Equals(subCode, StringComparison.OrdinalIgnoreCase));
                if (subdivision == null) 
                { 
                    // Auto-create Project and Subdivision
                    var project = projects.FirstOrDefault(p => p.ProjectName.Equals(subCode, StringComparison.OrdinalIgnoreCase));
                    if (project == null)
                    {
                        project = new Domain.Entities.Project {
                            ProjectCode = subCode.Length > 10 ? subCode.Substring(0, 10).ToUpper() : subCode.ToUpper(),
                            ProjectName = subCode,
                            Location = "Chưa cập nhật (Tự động tạo từ Import)",
                            LegalStatus = "Chưa cập nhật",
                            IsActive = true
                        };
                        project = await projectRepo.CreateAsync(project, ct);
                        projects.Add(project);
                    }

                    subdivision = new Domain.Entities.Subdivision {
                        ProjectId = project.ProjectId,
                        SubdivisionCode = subCode.Length > 20 ? subCode.Substring(0, 20).ToUpper() : subCode.ToUpper(),
                        SubdivisionName = subCode,
                        TotalUnits = 0
                    };
                    subdivision = await projectRepo.AddSubdivisionAsync(subdivision, ct);
                    subdivisions.Add(subdivision);
                }

                var uniqueKey = $"{subdivision.SubdivisionId}_{techCode}";
                if (existingCodes.Contains(uniqueKey))
                {
                    errors.Add($"Dòng {rowIdx}: Mã KT '{techCode}' đã tồn tại trong phân khu '{subCode}'. Bỏ qua.");
                    rowIdx++;
                    continue;
                }

                var propType = propTypes.FirstOrDefault(t => t.TypeCode.Equals(typeCode, StringComparison.OrdinalIgnoreCase) || t.TypeName.Equals(typeCode, StringComparison.OrdinalIgnoreCase));
                if (propType == null && !string.IsNullOrEmpty(typeCode))
                {
                    var typeLower = typeCode.ToLower();
                    if (typeLower.Contains("căn hộ") || typeLower.Contains("chung cư")) propType = propTypes.FirstOrDefault(p => p.PropertyTypeId == 3);
                    else if (typeLower.Contains("biệt thự")) propType = propTypes.FirstOrDefault(p => p.PropertyTypeId == 1);
                    else if (typeLower.Contains("nhà phố") || typeLower.Contains("shophouse")) propType = propTypes.FirstOrDefault(p => p.PropertyTypeId == 2);
                    else propType = propTypes.FirstOrDefault(p => p.PropertyTypeId == 4); // Lô đất
                }

                var constStatus = constStatuses.FirstOrDefault(c => c.StatusCode.Equals(constrCode, StringComparison.OrdinalIgnoreCase) || c.StatusName.Equals(constrCode, StringComparison.OrdinalIgnoreCase));
                if (constStatus == null && !string.IsNullOrEmpty(constrCode))
                {
                    var codeLower = constrCode.ToLower();
                    if (codeLower.Contains("đang xây") || codeLower.Contains("đang thi")) constStatus = constStatuses.FirstOrDefault(c => c.StatusId == 2);
                    else if (codeLower.Contains("sắp bàn giao") || codeLower.Contains("cất nóc") || codeLower.Contains("hoàn thiện")) constStatus = constStatuses.FirstOrDefault(c => c.StatusId == 4);
                    else if (codeLower.Contains("đã bàn giao") || codeLower.Contains("nghiệm thu")) constStatus = constStatuses.FirstOrDefault(c => c.StatusId == 5);
                    else constStatus = constStatuses.FirstOrDefault(c => c.StatusId == 1); // Chưa thi công
                }

                if (propType == null) { errors.Add($"Dòng {rowIdx}: Loại BĐS '{typeCode}' không hợp lệ."); rowIdx++; continue; }
                if (constStatus == null) { errors.Add($"Dòng {rowIdx}: Trạng thái thi công '{constrCode}' không hợp lệ."); rowIdx++; continue; }

                decimal.TryParse(landAreaStr, out decimal landArea);
                decimal.TryParse(priceStr, out decimal price);

                var p = new Domain.Entities.Property
                {
                    TechnicalCode = techCode,
                    CommercialCode = string.IsNullOrEmpty(commCode) ? null : commCode,
                    SubdivisionId = subdivision.SubdivisionId,
                    PropertyTypeId = propType.PropertyTypeId,
                    ConstructionStatusId = constStatus.StatusId,
                    LandArea = landArea > 0 ? landArea : null,
                    FloorArea = landArea > 0 ? landArea : null, // Mặc định sàn = đất
                    OfficialPrice = price > 0 ? price : null,
                    SaleStatus = SaleStatus.Available,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                // Căn hộ fields
                if (int.TryParse(floorStr, out int floor)) p.Floor = floor;
                if (!string.IsNullOrEmpty(blockStr)) p.BuildingBlock = blockStr;
                if (int.TryParse(bedroomsStr, out int beds)) p.Bedrooms = beds;

                propertiesToInsert.Add(p);
                // Đánh dấu là đã xử lý trong batch này để tránh trùng lặp ngay trong file excel
                existingCodes.Add(uniqueKey);
                
                success++;
                rowIdx++;
            }

            if (propertiesToInsert.Any())
            {
                await repo.AddRangeAsync(propertiesToInsert, ct);
            }

            return Ok(ApiResponse.Ok(new ImportResultDto(rowIdx - 2, success, errors.Count, errors)));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ApiResponse.Fail($"Lỗi trong quá trình import: {ex.Message}"));
        }
    }

    [HttpGet("import-template")]
    [Authorize(Roles = "GiamDoc,QuanLy,Admin")]
    public IActionResult DownloadImportTemplate()
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Template_Import");

        // Headers
        var headers = new[] {
            "Mã Kỹ Thuật (*)", "Mã Thương Mại", "Phân Khu (*)", "Loại BĐS (*)", "Trạng Thái Thi Công (*)",
            "Diện tích (m2)", "Giá bán (VND)", "Tầng (Căn hộ)", "Tòa/Block (Căn hộ)", "Phòng ngủ (Căn hộ)"
        };

        for (int i = 0; i < headers.Length; i++)
        {
            worksheet.Cell(1, i + 1).Value = headers[i];
        }

        var headerRow = worksheet.Row(1);
        headerRow.Style.Font.Bold = true;
        headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;
        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Template_Import_BDS.xlsx");
    }

    private static PropertyListItemDto MapToListDto(Domain.Entities.Property p) => new(
        p.PropertyId, p.TechnicalCode, p.CommercialCode,
        p.Subdivision.SubdivisionName, p.Subdivision.Project.ProjectName,
        p.PropertyType.TypeName,
        p.LandArea, p.FloorArea, p.Frontage, p.Direction,
        p.OfficialPrice,
        p.LandArea.HasValue && p.LandArea > 0 && p.OfficialPrice.HasValue ? Math.Round(p.OfficialPrice.Value / p.LandArea.Value, 0) : null,
        p.PriceRumorMin, p.PriceRumorMax,
        p.SaleStatus.ToString(), p.ConstructionStatus.StatusName,
        p.LegalStatus, p.Notes,
        p.Floor, p.BuildingBlock, p.Bedrooms, p.Bathrooms, p.BalconyDirection
    );

    private static PropertyDetailDto MapToDetailDto(Domain.Entities.Property p) => new(
        p.PropertyId, p.TechnicalCode, p.CommercialCode,
        new ProjectRefDto(p.Subdivision.Project.ProjectId, p.Subdivision.Project.ProjectName),
        new SubdivisionRefDto(p.SubdivisionId, p.Subdivision.SubdivisionName),
        p.PropertyType.TypeName, p.ConstructionStatus.StatusName,
        p.LandArea, p.FloorArea, p.Frontage, p.Direction,
        p.OfficialPrice, p.PriceRumorMin, p.PriceRumorMax,
        p.SaleStatus.ToString(), p.LegalStatus, p.Notes,
        p.Floor, p.BuildingBlock, p.Bedrooms, p.Bathrooms, p.BalconyDirection,
        p.StatusHistory.Select(h => new StatusHistoryDto(h.OldStatus, h.NewStatus, h.ChangedByUser.FullName, h.ChangedAt, h.Reason))
    );
}
