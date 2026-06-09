using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhuongNamCRM.Domain.Entities;
using PhuongNamCRM.Domain.Enums;
using PhuongNamCRM.Infrastructure.Persistence;

namespace PhuongNamCRM.API.Controllers;

/// <summary>
/// Chỉ dùng trong môi trường Development để seed dữ liệu mẫu.
/// </summary>
[ApiController]
[Route("api/v1/dev")]
[AllowAnonymous]
public class DevController(AppDbContext db, IWebHostEnvironment env) : ControllerBase
{
    [HttpPost("seed")]
    public async Task<IActionResult> Seed(CancellationToken ct)
    {
        if (!env.IsDevelopment())
            return Forbid();

        // Idempotent: chỉ seed nếu chưa có Project
        if (await db.Projects.AnyAsync(ct))
            return Ok(new { message = "Dữ liệu đã tồn tại, bỏ qua." });

        // ── 1. Project: Ecocity Premia ────────────────────────────────────────
        var project = new Project
        {
            ProjectCode = "ECO01",
            ProjectName = "Ecocity Premia",
            Location = "Bình Chánh, TP.HCM",
            TotalArea = 150m,
            LegalStatus = "Đã có 1/500",
            StartDate = new DateOnly(2023, 6, 1),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
        };
        db.Projects.Add(project);
        await db.SaveChangesAsync(ct);

        // ── 2. Subdivisions ───────────────────────────────────────────────────
        var subdivisions = new[]
        {
            new Subdivision { ProjectId = project.ProjectId, SubdivisionCode = "LDN", SubdivisionName = "London",  TotalUnits = 80,  Description = "Biệt thự song lập ven hồ",           CreatedAt = DateTime.UtcNow },
            new Subdivision { ProjectId = project.ProjectId, SubdivisionCode = "PAR", SubdivisionName = "Paris",   TotalUnits = 60,  Description = "Nhà phố thương mại trục chính",       CreatedAt = DateTime.UtcNow },
            new Subdivision { ProjectId = project.ProjectId, SubdivisionCode = "GNV", SubdivisionName = "Geneva",  TotalUnits = 45,  Description = "Biệt thự đơn lập view sông",         CreatedAt = DateTime.UtcNow },
            new Subdivision { ProjectId = project.ProjectId, SubdivisionCode = "MI",  SubdivisionName = "Milano",  TotalUnits = 70,  Description = "Căn hộ cao tầng tiện ích đầy đủ",   CreatedAt = DateTime.UtcNow },
            new Subdivision { ProjectId = project.ProjectId, SubdivisionCode = "MA",  SubdivisionName = "Madrid",  TotalUnits = 55,  Description = "Lô đất nền khu thương mại dịch vụ", CreatedAt = DateTime.UtcNow },
        };
        db.Subdivisions.AddRange(subdivisions);
        await db.SaveChangesAsync(ct);

        var ldnId = subdivisions[0].SubdivisionId;
        var parId = subdivisions[1].SubdivisionId;
        var gnvId = subdivisions[2].SubdivisionId;
        var miId  = subdivisions[3].SubdivisionId;
        var maId  = subdivisions[4].SubdivisionId;

        // PropertyType IDs (seeded by migration)
        const int BT = 1, NP = 2, CH = 3, LO = 4;
        // ConstructionStatus IDs
        const int CHUA = 1, DANG = 2, CAT_NOC = 3, HOAN_THIEN = 4, NGHIEM_THU = 5;

        // ── 3. Properties ─────────────────────────────────────────────────────
        var props = new List<Property>();

        // London — Biệt thự (12 lô)
        var ldnData = new[]
        {
            ("L01", "LDN-BT-01", SaleStatus.Available,  8_500_000_000m, 220m, HOAN_THIEN),
            ("L02", "LDN-BT-02", SaleStatus.Reserved,   8_700_000_000m, 225m, HOAN_THIEN),
            ("L03", "LDN-BT-03", SaleStatus.Deposited,  9_200_000_000m, 240m, NGHIEM_THU),
            ("L04", "LDN-BT-04", SaleStatus.Sold,       9_800_000_000m, 260m, NGHIEM_THU),
            ("L05", "LDN-BT-05", SaleStatus.Available,  7_900_000_000m, 200m, CAT_NOC),
            ("L06", "LDN-BT-06", SaleStatus.Available,  8_100_000_000m, 210m, CAT_NOC),
            ("L07", "LDN-BT-07", SaleStatus.Available,  8_300_000_000m, 215m, DANG),
            ("L08", "LDN-BT-08", SaleStatus.Reserved,   8_600_000_000m, 222m, DANG),
            ("L09", "LDN-BT-09", SaleStatus.Available,  7_500_000_000m, 195m, CHUA),
            ("L10", "LDN-BT-10", SaleStatus.Sold,      10_200_000_000m, 270m, NGHIEM_THU),
            ("L11", "LDN-BT-11", SaleStatus.Available,  8_000_000_000m, 205m, CHUA),
            ("L12", "LDN-BT-12", SaleStatus.Available,  8_400_000_000m, 218m, HOAN_THIEN),
        };
        foreach (var (comm, tech, status, price, area, csId) in ldnData)
            props.Add(new Property { SubdivisionId = ldnId, PropertyTypeId = BT, ConstructionStatusId = csId, TechnicalCode = tech, CommercialCode = comm, LandArea = area, OfficialPrice = price, PriceRumorMin = price * 0.9m, PriceRumorMax = price * 1.1m, SaleStatus = status, Direction = "Đông Nam", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });

        // Paris — Nhà phố (10 lô)
        var parData = new[]
        {
            ("P01","PAR-NP-01", SaleStatus.Available,  6_500_000_000m, 120m, NGHIEM_THU),
            ("P02","PAR-NP-02", SaleStatus.Sold,       6_800_000_000m, 125m, NGHIEM_THU),
            ("P03","PAR-NP-03", SaleStatus.Deposited,  7_000_000_000m, 130m, HOAN_THIEN),
            ("P04","PAR-NP-04", SaleStatus.Available,  6_200_000_000m, 115m, HOAN_THIEN),
            ("P05","PAR-NP-05", SaleStatus.Reserved,   6_900_000_000m, 128m, CAT_NOC),
            ("P06","PAR-NP-06", SaleStatus.Available,  6_400_000_000m, 118m, CAT_NOC),
            ("P07","PAR-NP-07", SaleStatus.Available,  5_900_000_000m, 110m, DANG),
            ("P08","PAR-NP-08", SaleStatus.Sold,       7_200_000_000m, 135m, NGHIEM_THU),
            ("P09","PAR-NP-09", SaleStatus.Available,  6_100_000_000m, 112m, CHUA),
            ("P10","PAR-NP-10", SaleStatus.Available,  6_600_000_000m, 122m, DANG),
        };
        foreach (var (comm, tech, status, price, area, csId) in parData)
            props.Add(new Property { SubdivisionId = parId, PropertyTypeId = NP, ConstructionStatusId = csId, TechnicalCode = tech, CommercialCode = comm, LandArea = area, OfficialPrice = price, PriceRumorMin = price * 0.88m, PriceRumorMax = price * 1.08m, SaleStatus = status, Direction = "Tây Bắc", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });

        // Geneva — Biệt thự đơn lập (8 lô)
        var gnvData = new[]
        {
            ("GV01","GNV-BT-01", SaleStatus.Available,  12_000_000_000m, 300m, HOAN_THIEN),
            ("GV02","GNV-BT-02", SaleStatus.Sold,       13_500_000_000m, 320m, NGHIEM_THU),
            ("GV03","GNV-BT-03", SaleStatus.Reserved,   11_500_000_000m, 290m, HOAN_THIEN),
            ("GV04","GNV-BT-04", SaleStatus.Available,  14_000_000_000m, 350m, NGHIEM_THU),
            ("GV05","GNV-BT-05", SaleStatus.Deposited,  12_800_000_000m, 310m, HOAN_THIEN),
            ("GV06","GNV-BT-06", SaleStatus.Available,  11_200_000_000m, 280m, CAT_NOC),
            ("GV07","GNV-BT-07", SaleStatus.Available,  10_800_000_000m, 270m, DANG),
            ("GV08","GNV-BT-08", SaleStatus.Sold,       15_000_000_000m, 380m, NGHIEM_THU),
        };
        foreach (var (comm, tech, status, price, area, csId) in gnvData)
            props.Add(new Property { SubdivisionId = gnvId, PropertyTypeId = BT, ConstructionStatusId = csId, TechnicalCode = tech, CommercialCode = comm, LandArea = area, OfficialPrice = price, PriceRumorMin = price * 0.9m, PriceRumorMax = price * 1.15m, SaleStatus = status, Direction = "Nam", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });

        // Milano — Căn hộ (10 lô)
        var miData = new[]
        {
            ("MI01","MI-CH-01", SaleStatus.Available,  3_200_000_000m, 85m,  NGHIEM_THU),
            ("MI02","MI-CH-02", SaleStatus.Sold,       3_500_000_000m, 92m,  NGHIEM_THU),
            ("MI03","MI-CH-03", SaleStatus.Reserved,   2_900_000_000m, 78m,  HOAN_THIEN),
            ("MI04","MI-CH-04", SaleStatus.Available,  3_800_000_000m, 105m, HOAN_THIEN),
            ("MI05","MI-CH-05", SaleStatus.Available,  2_700_000_000m, 72m,  CAT_NOC),
            ("MI06","MI-CH-06", SaleStatus.Deposited,  4_200_000_000m, 115m, NGHIEM_THU),
            ("MI07","MI-CH-07", SaleStatus.Available,  3_100_000_000m, 82m,  DANG),
            ("MI08","MI-CH-08", SaleStatus.Sold,       4_500_000_000m, 120m, NGHIEM_THU),
            ("MI09","MI-CH-09", SaleStatus.Available,  2_800_000_000m, 75m,  CHUA),
            ("MI10","MI-CH-10", SaleStatus.Available,  3_400_000_000m, 90m,  CAT_NOC),
        };
        foreach (var (comm, tech, status, price, area, csId) in miData)
            props.Add(new Property { SubdivisionId = miId, PropertyTypeId = CH, ConstructionStatusId = csId, TechnicalCode = tech, CommercialCode = comm, LandArea = area, FloorArea = area * 2.5m, OfficialPrice = price, PriceRumorMin = price * 0.85m, PriceRumorMax = price * 1.05m, SaleStatus = status, Direction = "Đông", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });

        // Madrid — Lô đất (10 lô)
        var maData = new[]
        {
            ("MA01","MA-LO-01", SaleStatus.Available,  2_100_000_000m, 150m, CHUA),
            ("MA02","MA-LO-02", SaleStatus.Reserved,   2_300_000_000m, 165m, CHUA),
            ("MA03","MA-LO-03", SaleStatus.Available,  1_900_000_000m, 140m, CHUA),
            ("MA04","MA-LO-04", SaleStatus.Sold,       2_500_000_000m, 175m, CHUA),
            ("MA05","MA-LO-05", SaleStatus.Available,  2_200_000_000m, 158m, CHUA),
            ("MA06","MA-LO-06", SaleStatus.Available,  2_000_000_000m, 145m, CHUA),
            ("MA07","MA-LO-07", SaleStatus.Deposited,  2_400_000_000m, 170m, CHUA),
            ("MA08","MA-LO-08", SaleStatus.Available,  1_850_000_000m, 138m, CHUA),
            ("MA09","MA-LO-09", SaleStatus.Available,  2_150_000_000m, 152m, CHUA),
            ("MA10","MA-LO-10", SaleStatus.Sold,       2_600_000_000m, 180m, CHUA),
        };
        foreach (var (comm, tech, status, price, area, csId) in maData)
            props.Add(new Property { SubdivisionId = maId, PropertyTypeId = LO, ConstructionStatusId = csId, TechnicalCode = tech, CommercialCode = comm, LandArea = area, OfficialPrice = price, PriceRumorMin = price * 0.85m, PriceRumorMax = price * 1.1m, SaleStatus = status, Direction = "Bắc", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });

        db.Properties.AddRange(props);
        await db.SaveChangesAsync(ct);

        // ── 4. Sample Customers ────────────────────────────────────────────────
        var customers = new[]
        {
            new Customer { FullName = "Trần Văn An",       PhoneNumber = "0901111001", Email = "tranvan.an@gmail.com",    LeadStatus = LeadStatus.Negotiating, Priority = CustomerPriority.Hot,  LeadSourceId = 1, AssignedSalesId = 3, InterestedAreas = "London",       BudgetMin = 8_000_000_000m, BudgetMax = 10_000_000_000m, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Customer { FullName = "Nguyễn Thị Bình",   PhoneNumber = "0902222002", Email = "nguyen.binh@gmail.com",   LeadStatus = LeadStatus.Interested,  Priority = CustomerPriority.Warm, LeadSourceId = 2, AssignedSalesId = 3, InterestedAreas = "Paris",        BudgetMin = 6_000_000_000m, BudgetMax = 7_500_000_000m, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Customer { FullName = "Lê Minh Cường",     PhoneNumber = "0903333003", Email = null,                      LeadStatus = LeadStatus.New,         Priority = CustomerPriority.Cold, LeadSourceId = 4, AssignedSalesId = 3, InterestedAreas = "Geneva",       BudgetMin = 11_000_000_000m, BudgetMax = 15_000_000_000m, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Customer { FullName = "Phạm Thu Dung",     PhoneNumber = "0904444004", Email = "pham.dung@yahoo.com",     LeadStatus = LeadStatus.Deposited,   Priority = CustomerPriority.Hot,  LeadSourceId = 3, AssignedSalesId = 3, InterestedAreas = "London,Paris", BudgetMin = 8_000_000_000m, BudgetMax = 10_000_000_000m, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Customer { FullName = "Hoàng Văn Dũng",   PhoneNumber = "0905555005", Email = "hv.dung@gmail.com",       LeadStatus = LeadStatus.Contacted,   Priority = CustomerPriority.Warm, LeadSourceId = 5, AssignedSalesId = 3, InterestedAreas = "Milano",       BudgetMin = 3_000_000_000m, BudgetMax = 5_000_000_000m, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Customer { FullName = "Vũ Thị Oanh",      PhoneNumber = "0906666006", Email = "vu.oanh@gmail.com",       LeadStatus = LeadStatus.Negotiating, Priority = CustomerPriority.Hot,  LeadSourceId = 1, AssignedSalesId = 3, InterestedAreas = "Geneva",       BudgetMin = 12_000_000_000m, BudgetMax = 16_000_000_000m, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Customer { FullName = "Đỗ Thanh Phong",   PhoneNumber = "0907777007", Email = "do.phong@gmail.com",      LeadStatus = LeadStatus.New,         Priority = CustomerPriority.Cold, LeadSourceId = 2, AssignedSalesId = null, InterestedAreas = "Madrid",    BudgetMin = 2_000_000_000m, BudgetMax = 2_500_000_000m, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Customer { FullName = "Trần Thị Mỹ Linh", PhoneNumber = "0908888008", Email = "linh.tran@gmail.com",     LeadStatus = LeadStatus.ClosedWon,   Priority = CustomerPriority.Hot,  LeadSourceId = 3, AssignedSalesId = 3, InterestedAreas = "London",       BudgetMin = 9_000_000_000m, BudgetMax = 11_000_000_000m, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
        };
        db.Customers.AddRange(customers);
        await db.SaveChangesAsync(ct);

        return Ok(new
        {
            message = "Seed thành công!",
            project = project.ProjectName,
            subdivisions = subdivisions.Length,
            properties = props.Count,
            customers = customers.Length
        });
    }

    [HttpPost("seed-campaigns")]
    public async Task<IActionResult> SeedCampaigns(CancellationToken ct)
    {
        if (!env.IsDevelopment()) return Forbid();
        if (await db.Campaigns.AnyAsync(ct))
            return Ok(new { message = "Campaigns đã tồn tại, bỏ qua." });

        // Seed dùng user 1 (Giám Đốc) làm người tạo
        var campaigns = new[]
        {
            new Campaign { Name = "Ra mắt London Phase 2",    Channel = "Facebook Ads", Budget = 50_000_000m, Spent = 38_200_000m, Status = CampaignStatus.Active,  StartDate = new DateOnly(2026,5,1),  EndDate = new DateOnly(2026,5,31), CreatedByUserId = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Campaign { Name = "Open House Geneva",           Channel = "Zalo OA",      Budget = 20_000_000m, Spent = 15_800_000m, Status = CampaignStatus.Active,  StartDate = new DateOnly(2026,5,10), EndDate = new DateOnly(2026,5,25), CreatedByUserId = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Campaign { Name = "Email Blast Paris Q2",        Channel = "Email",         Budget = 5_000_000m,  Spent = 5_000_000m,  Status = CampaignStatus.Ended,   StartDate = new DateOnly(2026,4,1),  EndDate = new DateOnly(2026,4,30), CreatedByUserId = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Campaign { Name = "Chương trình Referral Q2",     Channel = "Giới thiệu",   Budget = 0m,          Spent = 0m,          Status = CampaignStatus.Active,  StartDate = new DateOnly(2026,1,1),  EndDate = new DateOnly(2026,12,31),CreatedByUserId = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Campaign { Name = "Google Search Ads Tháng 5",  Channel = "Google Ads",   Budget = 30_000_000m, Spent = 12_400_000m, Status = CampaignStatus.Active,  StartDate = new DateOnly(2026,5,15), EndDate = new DateOnly(2026,6,15), CreatedByUserId = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
        };
        db.Campaigns.AddRange(campaigns);
        await db.SaveChangesAsync(ct);

        return Ok(new { message = "Seed campaigns thành công!", count = campaigns.Length });
    }
}
