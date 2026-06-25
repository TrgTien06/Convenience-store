using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using ConvenienceStore.Application.Interfaces;
using ConvenienceStore.Infrastructure.Data;

namespace ConvenienceStore.Infrastructure.Services;

public class ReportService : IReportService
{
    private readonly AppDbContext _context;

    public ReportService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<byte[]> ExportRevenueReportAsync(int? storeId, DateTime fromDate, DateTime toDate)
    {
        var query = _context.Orders
            .Include(o => o.Store)
            .Include(o => o.Customer)
            .Where(o => o.CreatedAt >= fromDate && o.CreatedAt <= toDate && o.Status == "COMPLETED");

        if (storeId.HasValue)
            query = query.Where(o => o.StoreId == storeId.Value);

        var orders = await query.OrderByDescending(o => o.CreatedAt).ToListAsync();

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Doanh thu");

        // Header
        ws.Cell(1, 1).Value = "BÁO CÁO DOANH THU";
        ws.Range(1, 1, 1, 8).Merge().Style.Font.SetBold(true).Font.SetFontSize(16)
            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        ws.Cell(2, 1).Value = $"Từ {fromDate:dd/MM/yyyy} đến {toDate:dd/MM/yyyy}";
        ws.Range(2, 1, 2, 8).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
            .Font.SetItalic(true);

        // Column headers
        var headers = new[] { "Mã ĐH", "Ngày", "Cửa hàng", "Khách hàng", "Loại", "Tạm tính", "Giảm giá", "Tổng tiền" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(4, i + 1).Value = headers[i];
            ws.Cell(4, i + 1).Style.Font.SetBold(true)
                .Fill.SetBackgroundColor(XLColor.FromHtml("#3b82f6"))
                .Font.SetFontColor(XLColor.White)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        }

        // Data
        int row = 5;
        decimal totalRevenue = 0;
        foreach (var o in orders)
        {
            ws.Cell(row, 1).Value = $"#{o.OrderId}";
            ws.Cell(row, 2).Value = o.CreatedAt.ToString("dd/MM/yyyy HH:mm");
            ws.Cell(row, 3).Value = o.Store?.Name ?? $"Store #{o.StoreId}";
            ws.Cell(row, 4).Value = o.Customer?.FullName ?? "Khách vãng lai";
            ws.Cell(row, 5).Value = o.OrderType;
            ws.Cell(row, 6).Value = o.Subtotal;
            ws.Cell(row, 6).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, 7).Value = o.DiscountAmount;
            ws.Cell(row, 7).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, 8).Value = o.TotalAmount;
            ws.Cell(row, 8).Style.NumberFormat.Format = "#,##0";
            totalRevenue += o.TotalAmount;

            if (row % 2 == 1)
                ws.Range(row, 1, row, 8).Style.Fill.SetBackgroundColor(XLColor.FromHtml("#f0f9ff"));

            row++;
        }

        // Summary
        row++;
        ws.Cell(row, 6).Value = "TỔNG:";
        ws.Cell(row, 6).Style.Font.SetBold(true);
        ws.Cell(row, 8).Value = totalRevenue;
        ws.Cell(row, 8).Style.NumberFormat.Format = "#,##0";
        ws.Cell(row, 8).Style.Font.SetBold(true).Font.SetFontColor(XLColor.FromHtml("#16a34a"));

        row++;
        ws.Cell(row, 1).Value = $"Tổng đơn: {orders.Count} | Trung bình: {(orders.Count > 0 ? totalRevenue / orders.Count : 0):N0}đ/đơn";
        ws.Range(row, 1, row, 8).Merge().Style.Font.SetItalic(true);

        ws.Columns().AdjustToContents();
        return WorkbookToBytes(workbook);
    }

    public async Task<byte[]> ExportInventoryReportAsync(int? storeId)
    {
        var query = _context.Inventories
            .Include(i => i.Product).ThenInclude(p => p.Category)
            .Include(i => i.Store)
            .AsQueryable();

        if (storeId.HasValue)
            query = query.Where(i => i.StoreId == storeId.Value);

        var items = await query.OrderBy(i => i.Product.Name).ToListAsync();

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Tồn kho");

        ws.Cell(1, 1).Value = "BÁO CÁO TỒN KHO";
        ws.Range(1, 1, 1, 7).Merge().Style.Font.SetBold(true).Font.SetFontSize(16)
            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        ws.Cell(2, 1).Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";
        ws.Range(2, 1, 2, 7).Merge().Style.Font.SetItalic(true)
            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

        var headers = new[] { "Sản phẩm", "SKU", "Danh mục", "Cửa hàng", "Tồn kho", "Tồn tối thiểu", "Trạng thái" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(4, i + 1).Value = headers[i];
            ws.Cell(4, i + 1).Style.Font.SetBold(true)
                .Fill.SetBackgroundColor(XLColor.FromHtml("#8b5cf6"))
                .Font.SetFontColor(XLColor.White);
        }

        int row = 5;
        foreach (var inv in items)
        {
            ws.Cell(row, 1).Value = inv.Product?.Name ?? "";
            ws.Cell(row, 2).Value = inv.Product?.Sku ?? "";
            ws.Cell(row, 3).Value = inv.Product?.Category?.Name ?? "";
            ws.Cell(row, 4).Value = inv.Store?.Name ?? "";
            ws.Cell(row, 5).Value = inv.Quantity;
            ws.Cell(row, 6).Value = inv.LowStockThreshold;

            var status = inv.Quantity <= 0 ? "Hết hàng" :
                         inv.Quantity <= inv.LowStockThreshold ? "Sắp hết" : "Đủ hàng";
            ws.Cell(row, 7).Value = status;

            if (status == "Hết hàng")
                ws.Cell(row, 7).Style.Font.SetFontColor(XLColor.Red).Font.SetBold(true);
            else if (status == "Sắp hết")
                ws.Cell(row, 7).Style.Font.SetFontColor(XLColor.FromHtml("#f59e0b")).Font.SetBold(true);
            else
                ws.Cell(row, 7).Style.Font.SetFontColor(XLColor.FromHtml("#16a34a"));

            if (row % 2 == 1)
                ws.Range(row, 1, row, 7).Style.Fill.SetBackgroundColor(XLColor.FromHtml("#faf5ff"));
            row++;
        }

        ws.Columns().AdjustToContents();
        return WorkbookToBytes(workbook);
    }

    public async Task<byte[]> ExportTopProductsReportAsync(int? storeId, DateTime fromDate, DateTime toDate, int topN = 20)
    {
        var query = _context.OrderItems
            .Include(oi => oi.Order)
            .Include(oi => oi.Product).ThenInclude(p => p.Category)
            .Where(oi => oi.Order.Status == "COMPLETED"
                && oi.Order.CreatedAt >= fromDate && oi.Order.CreatedAt <= toDate);

        if (storeId.HasValue)
            query = query.Where(oi => oi.Order.StoreId == storeId.Value);

        var topProducts = await query
            .GroupBy(oi => new { oi.ProductId, oi.Product.Name, oi.Product.Sku, Category = oi.Product.Category!.Name })
            .Select(g => new {
                g.Key.Name,
                g.Key.Sku,
                g.Key.Category,
                TotalSold = g.Sum(x => x.Quantity),
                TotalRevenue = g.Sum(x => x.LineTotal)
            })
            .OrderByDescending(x => x.TotalRevenue)
            .Take(topN)
            .ToListAsync();

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Top sản phẩm");

        ws.Cell(1, 1).Value = $"TOP {topN} SẢN PHẨM BÁN CHẠY";
        ws.Range(1, 1, 1, 6).Merge().Style.Font.SetBold(true).Font.SetFontSize(16)
            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        ws.Cell(2, 1).Value = $"Từ {fromDate:dd/MM/yyyy} đến {toDate:dd/MM/yyyy}";
        ws.Range(2, 1, 2, 6).Merge().Style.Font.SetItalic(true)
            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

        var headers = new[] { "#", "Sản phẩm", "SKU", "Danh mục", "SL bán", "Doanh thu" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(4, i + 1).Value = headers[i];
            ws.Cell(4, i + 1).Style.Font.SetBold(true)
                .Fill.SetBackgroundColor(XLColor.FromHtml("#f59e0b"))
                .Font.SetFontColor(XLColor.White);
        }

        int row = 5;
        int rank = 1;
        foreach (var p in topProducts)
        {
            ws.Cell(row, 1).Value = rank;
            ws.Cell(row, 2).Value = p.Name;
            ws.Cell(row, 3).Value = p.Sku;
            ws.Cell(row, 4).Value = p.Category;
            ws.Cell(row, 5).Value = p.TotalSold;
            ws.Cell(row, 6).Value = p.TotalRevenue;
            ws.Cell(row, 6).Style.NumberFormat.Format = "#,##0";

            if (rank <= 3)
                ws.Range(row, 1, row, 6).Style.Font.SetBold(true);

            if (row % 2 == 1)
                ws.Range(row, 1, row, 6).Style.Fill.SetBackgroundColor(XLColor.FromHtml("#fffbeb"));

            row++;
            rank++;
        }

        ws.Columns().AdjustToContents();
        return WorkbookToBytes(workbook);
    }

    public async Task<byte[]> ExportOrdersReportAsync(DateTime fromDate, DateTime toDate, string? status = null)
    {
        var query = _context.Orders
            .Include(o => o.Store)
            .Include(o => o.Customer)
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .Where(o => o.CreatedAt >= fromDate && o.CreatedAt <= toDate);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(o => o.Status == status);

        var orders = await query.OrderByDescending(o => o.CreatedAt).ToListAsync();

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Đơn hàng");

        ws.Cell(1, 1).Value = "BÁO CÁO ĐƠN HÀNG";
        ws.Range(1, 1, 1, 9).Merge().Style.Font.SetBold(true).Font.SetFontSize(16)
            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        ws.Cell(2, 1).Value = $"Từ {fromDate:dd/MM/yyyy} đến {toDate:dd/MM/yyyy}" +
            (status != null ? $" | Trạng thái: {status}" : "");
        ws.Range(2, 1, 2, 9).Merge().Style.Font.SetItalic(true)
            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

        var headers = new[] { "Mã ĐH", "Ngày", "Cửa hàng", "Khách hàng", "Loại", "Sản phẩm", "Thanh toán", "Trạng thái", "Tổng tiền" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(4, i + 1).Value = headers[i];
            ws.Cell(4, i + 1).Style.Font.SetBold(true)
                .Fill.SetBackgroundColor(XLColor.FromHtml("#10b981"))
                .Font.SetFontColor(XLColor.White);
        }

        int row = 5;
        foreach (var o in orders)
        {
            var productNames = string.Join(", ", o.OrderItems.Select(oi => $"{oi.Product?.Name ?? "?"} x{oi.Quantity}"));
            ws.Cell(row, 1).Value = $"#{o.OrderId}";
            ws.Cell(row, 2).Value = o.CreatedAt.ToString("dd/MM/yyyy HH:mm");
            ws.Cell(row, 3).Value = o.Store?.Name ?? "";
            ws.Cell(row, 4).Value = o.Customer?.FullName ?? "Khách vãng lai";
            ws.Cell(row, 5).Value = o.OrderType;
            ws.Cell(row, 6).Value = productNames.Length > 100 ? productNames[..97] + "..." : productNames;
            ws.Cell(row, 7).Value = o.PaymentMethod;
            ws.Cell(row, 8).Value = o.Status;
            ws.Cell(row, 9).Value = o.TotalAmount;
            ws.Cell(row, 9).Style.NumberFormat.Format = "#,##0";

            if (row % 2 == 1)
                ws.Range(row, 1, row, 9).Style.Fill.SetBackgroundColor(XLColor.FromHtml("#f0fdf4"));
            row++;
        }

        row++;
        ws.Cell(row, 1).Value = $"Tổng: {orders.Count} đơn";
        ws.Cell(row, 1).Style.Font.SetBold(true);

        ws.Columns().AdjustToContents();
        return WorkbookToBytes(workbook);
    }

    private static byte[] WorkbookToBytes(XLWorkbook workbook)
    {
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
