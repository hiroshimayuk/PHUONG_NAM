using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhuongNamCRM.Application.Interfaces;
using PhuongNamCRM.Domain.Entities;
using PhuongNamCRM.Domain.Enums;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using PropertyStats = PhuongNamCRM.Application.Interfaces.PropertyStatsSummary;
using TxFilter = PhuongNamCRM.Application.Interfaces.TransactionFilter;

namespace PhuongNamCRM.API.Controllers;

/// <summary>
/// Xuất báo cáo Excel/PDF cho trang /bao-cao.
/// </summary>
[ApiController]
[Route("api/v1/reports")]
[Authorize]
public class ReportsController(
    IPropertyRepository propertyRepo,
    ITransactionRepository txRepo,
    ICommissionRuleRepository ruleRepo) : ControllerBase
{
    // ── GET /api/v1/reports/export/excel ────────────────────────────────────
    /// <summary>Xuất báo cáo tổng quan dạng Excel (.xlsx).</summary>
    [HttpGet("export/excel")]
    public async Task<IActionResult> ExportExcel(CancellationToken ct)
    {
        var (statsData, txData, commRules) = await LoadDataAsync(ct);

        using var wb = new XLWorkbook();

        // ─ Sheet 1: Tổng quan Giỏ hàng ────────────────────────────────────
        var wsOverview = wb.Worksheets.Add("Tổng quan Giỏ hàng");
        StyleHeader(wsOverview, "BÁO CÁO TỔNG QUAN GIỎ HÀNG - ECOCITY PREMIA", 8);

        var headers1 = new[] { "Phân khu", "Tổng lô", "Còn hàng", "Đặt chỗ", "Đặt cọc", "Đã bán", "Hấp thụ (%)", "Doanh thu (VND)" };
        WriteRow(wsOverview, 3, headers1, isHeader: true);

        int row = 4;
        decimal totalRevenue = 0;
        int totalLots = 0, totalSold = 0;

        foreach (var s in statsData)
        {
            var absorption = s.Total > 0 ? Math.Round((decimal)s.Sold / s.Total * 100, 1) : 0;
            wsOverview.Cell(row, 1).Value = s.SubdivisionName;
            wsOverview.Cell(row, 2).Value = s.Total;
            wsOverview.Cell(row, 3).Value = s.Available;
            wsOverview.Cell(row, 4).Value = s.Reserved;
            wsOverview.Cell(row, 5).Value = s.Deposited;
            wsOverview.Cell(row, 6).Value = s.Sold;
            wsOverview.Cell(row, 7).Value = absorption;
            wsOverview.Cell(row, 7).Style.NumberFormat.Format = "0.0\"%\"";
            wsOverview.Cell(row, 8).Value = s.TotalRevenue;
            wsOverview.Cell(row, 8).Style.NumberFormat.Format = "#,##0";
            totalRevenue += s.TotalRevenue;
            totalLots += s.Total;
            totalSold += s.Sold;
            row++;
        }

        // Total row
        var totalRow = wsOverview.Row(row);
        totalRow.Style.Font.Bold = true;
        totalRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#1e3a5f");
        totalRow.Style.Font.FontColor = XLColor.White;
        wsOverview.Cell(row, 1).Value = "TỔNG CỘNG";
        wsOverview.Cell(row, 2).Value = totalLots;
        wsOverview.Cell(row, 6).Value = totalSold;
        wsOverview.Cell(row, 7).Value = totalLots > 0 ? Math.Round((decimal)totalSold / totalLots * 100, 1) : 0;
        wsOverview.Cell(row, 7).Style.NumberFormat.Format = "0.0\"%\"";
        wsOverview.Cell(row, 8).Value = totalRevenue;
        wsOverview.Cell(row, 8).Style.NumberFormat.Format = "#,##0";
        wsOverview.Columns().AdjustToContents();

        // ─ Sheet 2: Giao dịch gần đây ─────────────────────────────────────
        var wsTx = wb.Worksheets.Add("Giao dịch");
        StyleHeader(wsTx, "DANH SÁCH GIAO DỊCH", 8);
        var headers2 = new[] { "Mã GD", "Lô đất", "Phân khu", "Khách hàng", "Sale", "Giá bán (VND)", "Chiết khấu (VND)", "Thành tiền (VND)", "Trạng thái", "Ngày tạo" };
        WriteRow(wsTx, 3, headers2, isHeader: true);

        int txRow = 4;
        foreach (var tx in txData)
        {
            wsTx.Cell(txRow, 1).Value = tx.TransactionId;
            wsTx.Cell(txRow, 2).Value = tx.Property?.CommercialCode ?? tx.Property?.TechnicalCode ?? "—";
            wsTx.Cell(txRow, 3).Value = tx.Property?.Subdivision?.SubdivisionName ?? "—";
            wsTx.Cell(txRow, 4).Value = tx.Customer?.FullName ?? "—";
            wsTx.Cell(txRow, 5).Value = tx.SalesUser?.FullName ?? "—";
            wsTx.Cell(txRow, 6).Value = tx.AgreedPrice;
            wsTx.Cell(txRow, 6).Style.NumberFormat.Format = "#,##0";
            wsTx.Cell(txRow, 7).Value = tx.DiscountAmount;
            wsTx.Cell(txRow, 7).Style.NumberFormat.Format = "#,##0";
            wsTx.Cell(txRow, 8).Value = tx.FinalPrice;
            wsTx.Cell(txRow, 8).Style.NumberFormat.Format = "#,##0";
            wsTx.Cell(txRow, 9).Value = tx.Status.ToString();
            wsTx.Cell(txRow, 10).Value = tx.CreatedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
            txRow++;
        }
        wsTx.Columns().AdjustToContents();

        // ─ Sheet 3: Hoa hồng ───────────────────────────────────────────────
        var wsComm = wb.Worksheets.Add("Hoa hồng");
        StyleHeader(wsComm, "BẢNG HOA HỒNG NHÂN VIÊN KINH DOANH", 6);
        var headers3 = new[] { "Nhân viên", "Loại BĐS", "Tỷ lệ (%)", "Số tiền HH (VND)", "Trạng thái", "Ngày tạo" };
        WriteRow(wsComm, 3, headers3, isHeader: true);

        var commItems = await txRepo.GetCommissionsPagedAsync(1, 500, ct);
        int commRow = 4;
        foreach (var c in commItems)
        {
            wsComm.Cell(commRow, 1).Value = c.SalesUser?.FullName ?? "—";
            wsComm.Cell(commRow, 2).Value = c.Transaction?.Property?.PropertyType?.TypeName ?? "—";
            wsComm.Cell(commRow, 3).Value = c.CommissionRate * 100;
            wsComm.Cell(commRow, 3).Style.NumberFormat.Format = "0.00\"%\"";
            wsComm.Cell(commRow, 4).Value = c.CommissionAmount;
            wsComm.Cell(commRow, 4).Style.NumberFormat.Format = "#,##0";
            wsComm.Cell(commRow, 5).Value = c.Status;
            wsComm.Cell(commRow, 6).Value = c.CreatedAt.ToLocalTime().ToString("dd/MM/yyyy");
            commRow++;
        }
        wsComm.Columns().AdjustToContents();

        // ─ Sheet 4: Quy tắc hoa hồng ──────────────────────────────────────
        var wsRules = wb.Worksheets.Add("Quy tắc Hoa hồng");
        StyleHeader(wsRules, "QUY TẮC HOA HỒNG THEO LOẠI BĐS", 5);
        var headers4 = new[] { "Tên quy tắc", "Loại BĐS", "Tỷ lệ (%)", "Mô tả", "Trạng thái" };
        WriteRow(wsRules, 3, headers4, isHeader: true);
        int ruleRow = 4;
        foreach (var r in commRules)
        {
            wsRules.Cell(ruleRow, 1).Value = r.RuleName;
            wsRules.Cell(ruleRow, 2).Value = r.PropertyType?.TypeName ?? "Mặc định (tất cả)";
            wsRules.Cell(ruleRow, 3).Value = r.Rate * 100;
            wsRules.Cell(ruleRow, 3).Style.NumberFormat.Format = "0.00\"%\"";
            wsRules.Cell(ruleRow, 4).Value = r.Description ?? "—";
            wsRules.Cell(ruleRow, 5).Value = r.IsActive ? "Đang áp dụng" : "Tắt";
            ruleRow++;
        }
        wsRules.Columns().AdjustToContents();

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        ms.Seek(0, SeekOrigin.Begin);

        var fileName = $"BaoCao_PhuongNam_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
        return File(ms.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileName);
    }

    // ── GET /api/v1/reports/export/pdf ──────────────────────────────────────
    /// <summary>Xuất báo cáo tổng quan dạng PDF.</summary>
    [HttpGet("export/pdf")]
    public async Task<IActionResult> ExportPdf(CancellationToken ct)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var (statsData, txData, _) = await LoadDataAsync(ct);

        var totalRevenue = statsData.Sum(s => s.TotalRevenue);
        var totalLots = statsData.Sum(s => s.Total);
        var totalSold = statsData.Sum(s => s.Sold);
        var convRate = totalLots > 0 ? Math.Round((decimal)totalSold / totalLots * 100, 1) : 0;

        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(1.5f, Unit.Centimetre);
                page.DefaultTextStyle(t => t.FontFamily("Arial").FontSize(9));

                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("CÔNG TY TNHH BĐS VÀ XÂY DỰNG PHƯƠNG NAM")
                                .Bold().FontSize(13).FontColor(Color.FromHex("#1e3a5f"));
                            c.Item().Text("BÁO CÁO TỔNG QUAN KINH DOANH")
                                .FontSize(10).FontColor(Color.FromHex("#6b7280"));
                        });
                        row.ConstantItem(200).AlignRight().Column(c =>
                        {
                            c.Item().Text($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}")
                                .FontSize(8).FontColor(Color.FromHex("#9ca3af"));
                            c.Item().Text($"Dự án: Ecocity Premia")
                                .FontSize(8).FontColor(Color.FromHex("#9ca3af"));
                        });
                    });
                    col.Item().PaddingTop(4).LineHorizontal(1.5f).LineColor(Color.FromHex("#3b82f6"));
                });

                page.Content().PaddingTop(12).Column(col =>
                {
                    // KPI row
                    col.Item().Row(row =>
                    {
                        KpiCard(row, "💰 Tổng doanh thu", FormatMoney(totalRevenue), "#3b82f6");
                        KpiCard(row, "📊 Tỷ lệ hấp thụ", $"{convRate}%", "#10b981");
                        KpiCard(row, "🏠 Tổng lô đất", totalLots.ToString(), "#f59e0b");
                        KpiCard(row, "✅ Đã bán", totalSold.ToString(), "#8b5cf6");
                    });

                    col.Item().PaddingTop(16).Text("CHI TIẾT THEO PHÂN KHU")
                        .Bold().FontSize(10).FontColor(Color.FromHex("#1e3a5f"));

                    col.Item().PaddingTop(8).Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.RelativeColumn(3);
                            cols.RelativeColumn(1); cols.RelativeColumn(1);
                            cols.RelativeColumn(1); cols.RelativeColumn(1);
                            cols.RelativeColumn(1); cols.RelativeColumn(1.5f);
                            cols.RelativeColumn(2.5f);
                        });

                        var thBg = Color.FromHex("#1e3a5f");
                        TableHeader(table, thBg, "Phân khu", "Tổng lô", "Còn hàng", "Đặt chỗ", "Đặt cọc", "Đã bán", "Hấp thụ", "Doanh thu");

                        bool alt = false;
                        foreach (var s in statsData)
                        {
                            var bg = alt ? Color.FromHex("#f0f4f8") : Colors.White;
                            var abs = s.Total > 0 ? Math.Round((decimal)s.Sold / s.Total * 100, 1) : 0;
                            TableRow(table, bg,
                                s.SubdivisionName,
                                s.Total.ToString(),
                                s.Available.ToString(),
                                s.Reserved.ToString(),
                                s.Deposited.ToString(),
                                s.Sold.ToString(),
                                $"{abs}%",
                                FormatMoney(s.TotalRevenue));
                            alt = !alt;
                        }

                        // Total
                        TableRow(table, Color.FromHex("#dbeafe"), true,
                            "TỔNG CỘNG",
                            totalLots.ToString(), "—", "—", "—",
                            totalSold.ToString(), $"{convRate}%",
                            FormatMoney(totalRevenue));
                    });

                    // Recent transactions (top 10)
                    var top10 = txData.Take(10).ToList();
                    if (top10.Count > 0)
                    {
                        col.Item().PaddingTop(20).Text("GIAO DỊCH GẦN NHẤT (Top 10)")
                            .Bold().FontSize(10).FontColor(Color.FromHex("#1e3a5f"));

                        col.Item().PaddingTop(8).Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.ConstantColumn(30);
                                cols.RelativeColumn(2); cols.RelativeColumn(2.5f);
                                cols.RelativeColumn(2); cols.RelativeColumn(2);
                                cols.RelativeColumn(1.5f);
                            });

                            TableHeader(table, Color.FromHex("#1e3a5f"), "#", "Lô đất", "Khách hàng", "Sale", "Thành tiền", "Trạng thái");

                            bool alt2 = false;
                            int idx = 1;
                            foreach (var tx in top10)
                            {
                                var bg = alt2 ? Color.FromHex("#f0f4f8") : Colors.White;
                                TableRow(table, bg,
                                    idx.ToString(),
                                    tx.Property?.CommercialCode ?? tx.Property?.TechnicalCode ?? "—",
                                    tx.Customer?.FullName ?? "—",
                                    tx.SalesUser?.FullName ?? "—",
                                    FormatMoney(tx.FinalPrice),
                                    tx.Status.ToString());
                                alt2 = !alt2;
                                idx++;
                            }
                        });
                    }
                });

                page.Footer().AlignCenter()
                    .Text(t =>
                    {
                        t.Span("Phương Nam CRM — Trang ").FontSize(8).FontColor(Color.FromHex("#9ca3af"));
                        t.CurrentPageNumber().FontSize(8).FontColor(Color.FromHex("#9ca3af"));
                        t.Span(" / ").FontSize(8).FontColor(Color.FromHex("#9ca3af"));
                        t.TotalPages().FontSize(8).FontColor(Color.FromHex("#9ca3af"));
                    });
            });
        });

        var pdfBytes = doc.GeneratePdf();
        var fileName = $"BaoCao_PhuongNam_{DateTime.Now:yyyyMMdd_HHmm}.pdf";
        return File(pdfBytes, "application/pdf", fileName);
    }

    // ── Helpers ──────────────────────────────────────────────────────────────
    private async Task<(
        IEnumerable<PropertyStats> Stats,
        IEnumerable<Transaction> Transactions,
        IEnumerable<CommissionRule> Rules)>
        LoadDataAsync(CancellationToken ct)
    {
        var stats = await propertyRepo.GetStatisticsBySubdivisionAsync(null, ct);
        var txFilter = new TxFilter(Page: 1, PageSize: 200);
        var txResult = await txRepo.GetPagedAsync(txFilter, ct);
        var rules = await ruleRepo.GetAllAsync(ct);

        return (stats, txResult.Items, rules);
    }

    private static string FormatMoney(decimal v)
    {
        if (v >= 1_000_000_000) return $"{v / 1_000_000_000:F1} tỷ";
        if (v >= 1_000_000) return $"{v / 1_000_000:F0} tr";
        return $"{v:N0}";
    }

    private static void StyleHeader(IXLWorksheet ws, string title, int colSpan)
    {
        ws.Cell(1, 1).Value = title;
        ws.Range(1, 1, 1, colSpan).Merge();
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 13;
        ws.Cell(1, 1).Style.Font.FontColor = XLColor.FromHtml("#1e3a5f");
        ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Cell(2, 1).Value = $"Xuất ngày: {DateTime.Now:dd/MM/yyyy HH:mm} | Dự án: Ecocity Premia";
        ws.Range(2, 1, 2, colSpan).Merge();
        ws.Cell(2, 1).Style.Font.Italic = true;
        ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
    }

    private static void WriteRow(IXLWorksheet ws, int row, string[] values, bool isHeader)
    {
        for (int i = 0; i < values.Length; i++)
        {
            ws.Cell(row, i + 1).Value = values[i];
            if (isHeader)
            {
                ws.Cell(row, i + 1).Style.Font.Bold = true;
                ws.Cell(row, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#1e3a5f");
                ws.Cell(row, i + 1).Style.Font.FontColor = XLColor.White;
                ws.Cell(row, i + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }
        }
    }

    private static void KpiCard(RowDescriptor row, string label, string value, string color)
    {
        row.RelativeItem().Border(1).BorderColor(Color.FromHex("#e5e7eb"))
            .Background(Color.FromHex("#f8fafc")).Padding(8).Column(c =>
            {
                c.Item().Text(label).FontSize(8).FontColor(Color.FromHex("#6b7280"));
                c.Item().PaddingTop(4).Text(value).Bold().FontSize(14).FontColor(Color.FromHex(color));
            });
    }

    private static void TableHeader(TableDescriptor table, Color bg, params string[] headers)
    {
        table.Header(header =>
        {
            foreach (var h in headers)
            {
                header.Cell().Background(bg).Padding(5)
                    .Text(h).Bold().FontSize(8).FontColor(Colors.White).AlignCenter();
            }
        });
    }

    private static void TableRow(TableDescriptor table, Color bg, bool bold, params string[] cells)
    {
        foreach (var c in cells)
        {
            var txt = table.Cell().Background(bg).Padding(4).AlignCenter().Text(c).FontSize(8);
            if (bold) txt.Bold();
        }
    }

    private static void TableRow(TableDescriptor table, Color bg, params string[] cells)
    {
        foreach (var c in cells)
            table.Cell().Background(bg).Padding(4).AlignCenter().Text(c).FontSize(8);
    }
}
